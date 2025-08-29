using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using sgp_api.Models;
using sgp_api.Services;
using sgp_api.DTO;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly InvoiceServices _invoiceService;
        private readonly BlobService _blobService;
        public InvoiceController(ApplicationDbContext context, InvoiceServices invoiceService, BlobService blobService)
        {
            _context = context;
            _invoiceService = invoiceService;
            _blobService = blobService;
        }

        [Route("InvoiceStatus")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvoiceStatus>>> GetInvoiceStatus()
        {
            var invoiceStatus = await _context.InvoiceStatuses.ToListAsync();
            return invoiceStatus;
        }

        [Route("Search")]
        [HttpPost]
        public async Task<ActionResult<IEnumerable<Invoice>>> SearchInvoices([FromBody] SearchInvoiceDto searchDto)
        {
            var invoices = await _invoiceService.SearchInvoiceAsync(searchDto);

            return Ok(invoices);

        }

        [HttpPost]
        public async Task<ActionResult<InvoiceDto>> CreateInvoice(CreateInvoiceDto invoiceDto)
        {
            // Paso 1: Validar que la orden de compra exista
            var order = await _context.PurchaseOrders
                .Include(o => o.Invoices)
                .FirstOrDefaultAsync(o => o.PurchaseOrderId == invoiceDto.PurchaseOrderId);

            if (order == null)
            {
                return NotFound($"Order with ID {invoiceDto.PurchaseOrderId} not found.");
            }

            // Calcular el balance actual de la orden basado en las facturas ya existentes
            var currentBalance = order.Amount - order.Invoices.Sum(i => i.Amount);

            // Paso 2: Calcular el nuevo balance tras agregar la nueva factura
            var newBalance = currentBalance - invoiceDto.Amount;

            if (newBalance < 0)
            {
                return BadRequest("El monto de la factura no puede exceder el monto total de la orden.");
            }

            // Paso 3: Determinar el estado de la factura basado en el balance
            int statusId;
            if (newBalance == 0)
            {
                statusId = 1; // Pagado
            }
            else
            {
                statusId = 3; // Abonado
            }

            // Crear la nueva factura con los datos proporcionados
            var invoice = new Invoice
            {
                PurchaseOrderId = invoiceDto.PurchaseOrderId,
                Amount = invoiceDto.Amount,
                InvoiceNumber = invoiceDto.InvoiceNumber,
                Balance = newBalance,
                InvoiceDate = invoiceDto.InvoiceDate ?? DateTime.Now,
                Notes = invoiceDto.Notes,
                StatusId = statusId
            };

            // Generar el número de factura de forma similar a la orden de compra
            // Ejemplo de formato: AÑO + MES + SECUENCIA
            //var currentYear = DateTime.Now.Year;
            //var currentMonth = DateTime.Now.Month.ToString("D2");
            //var sequence = await _context.Invoices.CountAsync() + 1; // Incremental
            //invoice.InvoiceNumber = $"INV-{currentYear}{currentMonth}-{sequence:D4}";

            // Agregar la factura al contexto
            _context.Invoices.Add(invoice);

            // Actualizar el balance de la orden y guardar cambios

            await _context.SaveChangesAsync();

            // Paso 4: Procesar y guardar los archivos en Blob Storage
            var invoiceFiles = new List<InvoiceFile>();

            string containerName = "invoices"; // El nombre del contenedor de blobs
            string directoryName = invoice.InvoiceId.ToString(); // Directorio para organizar archivos por factura


            // Verificamos si ya existe algún archivo de este invoice en la base de datos
            bool directoryExists = await _context.InvoiceFiles
                .AnyAsync(f => f.InvoiceId == invoice.InvoiceId);

            foreach (var file in invoiceDto.Files.Where(f => f != null))
            {
                var uniqueFileName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

                using (var fileStream = file.OpenReadStream())
                {
                    // Utilizamos el mismo `directoryName` para todos los archivos de esta factura
                    var fileUrl = await _blobService.UploadBlobAsync(
                        fileStream,
                        uniqueFileName,
                        file.ContentType,
                        containerName,
                        directoryName
                    );

                    var invoiceFile = new InvoiceFile
                    {
                        InvoiceId = invoice.InvoiceId,
                        FileUrl = fileUrl,
                        FileName = uniqueFileName,
                        FileType = file.ContentType,
                        UploadDate = DateTime.Now
                    };
                    invoiceFiles.Add(invoiceFile);
                }
            }

            if (invoiceFiles.Any())
            {
                _context.InvoiceFiles.AddRange(invoiceFiles);
                await _context.SaveChangesAsync();
            }

            // Mapear la factura y sus archivos a DTO para la respuesta
            var invoiceDtoResult = new InvoiceDto
            {
                InvoiceId = invoice.InvoiceId,
                InvoiceNumber = invoice.InvoiceNumber,
                PurchaseOrderId = invoice.PurchaseOrderId,
                Amount = invoice.Amount,
                Balance = invoice.Balance,
                InvoiceDate = invoice.InvoiceDate,
                StatusId = invoice.StatusId,
                Notes = invoice.Notes,
#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.
                Files = invoiceFiles.Select(f => new InvoiceFileDto
                {
                    InvoiceFileId = f.InvoiceFileId,
                    FileUrl = f.FileUrl,
                    FileName = f.FileName,
                    FileType = f.FileType,
                    UploadDate = f.UploadDate
                }).ToList()
            };

            return Ok(invoiceDtoResult);
        }


        [HttpGet("{invoiceId}/files")]
        public async Task<ActionResult<List<InvoiceFileDto>>> GetInvoiceFiles(int invoiceId)
        {
            // Verificar si la factura existe
            var invoiceExists = await _context.Invoices.AnyAsync(i => i.InvoiceId == invoiceId);
            if (!invoiceExists)
            {
                return NotFound($"Invoice with ID {invoiceId} not found.");
            }

            // Obtener todos los archivos relacionados con la factura
            var invoiceFiles = await _context.InvoiceFiles
                .Where(f => f.InvoiceId == invoiceId)
                .Select(f => new InvoiceFileDto
                {
                    InvoiceFileId = f.InvoiceFileId,
                    InvoiceId = f.InvoiceId,
                    FileUrl = f.FileUrl,
                    FileName = f.FileName,
                    FileType = f.FileType,
                    UploadDate = f.UploadDate
                })
                .ToListAsync();

            return Ok(invoiceFiles);
        }

        [HttpPost("update-files")]
        public async Task<ActionResult> UpdateInvoiceFiles([FromForm] UpdateInvoiceFilesDto updateFilesDto)
        {
            // Paso 1: Validar que la factura exista
            var invoice = await _context.Invoices
                .Include(i => i.InvoiceFiles)
                .FirstOrDefaultAsync(i => i.InvoiceId == updateFilesDto.InvoiceId);

            if (invoice == null)
            {
                return NotFound(new { message = $"Invoice with ID {updateFilesDto.InvoiceId} not found." });
            }

            var containerName = "invoices";
            var directoryName = $"{invoice.InvoiceId}";

            // Variables de seguimiento
            var newInvoiceFiles = new List<InvoiceFile>();
            var failedFiles = new List<string>();
            var uploadedFiles = new List<string>();

            // Paso 2: Procesar y guardar los nuevos archivos en Blob Storage
            foreach (var file in updateFilesDto.NewFiles.Where(f => f != null))
            {
                var uniqueFileName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

                try
                {

                    using (var fileStream = file.OpenReadStream())
                    {
                        var fileUrl = await _blobService.UploadBlobAsync(
                            fileStream,
                            uniqueFileName,
                            file.ContentType,
                            containerName,
                            directoryName
                        );

                        var newFileRecord = new InvoiceFile
                        {
                            InvoiceId = invoice.InvoiceId,
                            FileUrl = fileUrl,
                            FileName = uniqueFileName,
                            FileType = file.ContentType,
                            UploadDate = DateTime.Now
                        };
                        newInvoiceFiles.Add(newFileRecord);
                        uploadedFiles.Add(uniqueFileName);
                    }
                }
                catch (Exception ex)
                {
                    // Agregar archivo a la lista de archivos fallidos con mensaje de error
                    failedFiles.Add($"{uniqueFileName}: {ex.Message}");
                }
            }

            // Paso 3: Guardar los nuevos registros de archivos en la base de datos
            if (newInvoiceFiles.Any())
            {
                _context.InvoiceFiles.AddRange(newInvoiceFiles);
                await _context.SaveChangesAsync();
            }

            // Paso 4: Crear respuesta detallada con el estado de cada archivo
            var response = new
            {
                message = "File processing completed.",
                uploadedFiles,
                failedFiles,
                totalFilesProcessed = uploadedFiles.Count + failedFiles.Count,
                successfulUploads = uploadedFiles.Count,
                failedUploads = failedFiles.Count
            };

            return Ok(response);
        }


        [HttpDelete("files/{fileId}")]
        public async Task<ActionResult> DeleteInvoiceFile(int fileId)
        {
            // Buscar el archivo en la base de datos
            var file = await _context.InvoiceFiles
                .Include(f => f.Invoice) // Asegurarse de incluir la relación con Invoice
                .FirstOrDefaultAsync(f => f.InvoiceFileId == fileId);

            if (file == null)
            {
                return NotFound(new { message = "Archivo no encontrado." });
            }

            // Intentar eliminar el archivo del Blob Storage
            var containerName = "invoices";
            var subdirectory = $"{file.Invoice.InvoiceId}";
            var deletedFromBlob = await _blobService.DeleteBlobAsync(file.FileUrl, containerName, subdirectory);

            if (!deletedFromBlob)
            {
                // Si no se eliminó en el blob, devuelve un error y no elimina de la base de datos
                return StatusCode(500, new { message = "Error al eliminar el archivo en el almacenamiento de blobs o archivo no encontrado." });
            }

            // Eliminar el registro en la base de datos
            _context.InvoiceFiles.Remove(file);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Archivo eliminado exitosamente." });
        }








    }
}

