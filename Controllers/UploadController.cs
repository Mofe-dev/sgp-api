using System;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using sgp_api.Models;
using OfficeOpenXml;
using System.ComponentModel.DataAnnotations;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        public UploadController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost]
        [Route("Excel")]
        public async Task<IActionResult> UploadCsv([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not selected");

            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            var errorMessages = new List<string>();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                stream.Position = 0;

                

                using var package = new ExcelPackage(stream);
                using var conn = new NpgsqlConnection(connectionString);
                await conn.OpenAsync();
                var worksheet = package.Workbook.Worksheets[0];
                var rowCount = worksheet.Dimension.Rows;

                // Eliminamos las filas vacias para evitar errores al insertar

                // Verificar filas con datos no vacíos
                for (int row = rowCount; row >= 1; row--)
                {
                    if (!string.IsNullOrEmpty(worksheet.Cells[row, 1].Text) || !string.IsNullOrEmpty(worksheet.Cells[row, 3].Text))
                    {
                        rowCount = row;
                        break;
                    }
                }

                var transaction = await conn.BeginTransactionAsync();

                try
                {
                    for (int row = 2; row <= rowCount; row++)
                    {

                        var productName = worksheet.Cells[row, 1].Text;
                        var description = worksheet.Cells[row, 2].Text;
                        var priceText = worksheet.Cells[row, 3].Text;
                        var unitIdText = worksheet.Cells[row, 4].Text;
                        

                        // Validar que ProductName y Price no estén vacíos
                        if (string.IsNullOrEmpty(productName) || string.IsNullOrEmpty(priceText))
                        {
                            errorMessages.Add($"Row {row}: ProductName and Price are required.");
                            continue;
                        }

                        // Intentar convertir Price a decimal
                        if (!decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
                        {
                            errorMessages.Add($"Row {row}: Invalid price format.");
                            continue;
                        }

                        // Intentar convertir UnitId a int (si no está vacío)
                        int? unitId = null;
                        if (!string.IsNullOrEmpty(unitIdText))
                        {
                            if (int.TryParse(unitIdText, out var unitIdValue))
                            {
                                unitId = unitIdValue;
                            }
                            else
                            {
                                errorMessages.Add($"Row {row}: Invalid unitId format.");
                                continue;
                            }
                        }

                        var record = new Product
                        {
                            ProductName = productName,
                            Description = description,
                            Price = price,
                            UnitId = unitId
                        };

                        var validationResults = new List<ValidationResult>();
                        var validationContext = new ValidationContext(record);
                        bool isValid = Validator.TryValidateObject(record, validationContext, validationResults, true);

                        if (!isValid)
                        {
                            foreach (var validationResult in validationResults)
                            {
                                errorMessages.Add($"Row {row}: {validationResult.ErrorMessage}");
                            }
                            continue;
                        }

                        var query = "INSERT INTO products (product_name, description, price, unit_id) VALUES (@Column1, @Column2, @Column3, @Column4)";

                        var cmd = new NpgsqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("Column1", record.ProductName);
                        cmd.Parameters.AddWithValue("Column2", record.Description);
                        cmd.Parameters.AddWithValue("Column3", record.Price);
                        cmd.Parameters.AddWithValue("Column4", record.UnitId);

                        await cmd.ExecuteNonQueryAsync();
                    }

                    if (errorMessages.Count == 0)
                    {
                        await transaction.CommitAsync();
                    }
                    else
                    {
                        await transaction.RollbackAsync();
                    }
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return BadRequest($"Error processing file: {ex.Message}");
                }
                finally
                {
                    await conn.CloseAsync();
                }
            }

            if (errorMessages.Count > 0)
                return BadRequest(new { message = "Some rows could not be inserted", errors = errorMessages });

            return Ok("File uploaded and data inserted successfully");
       
    }
	}
}

