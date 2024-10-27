
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace sgp_api.DTO;

public class ProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string? Description { get; set; }
    public bool? Active { get; set; } = true;
    public List<string> ImageUrls { get; set; } = new List<string>();
}

public class CreateProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string? Description { get; set; }
    public bool? Active { get; set; } = true;
    public List<IFormFile> Images { get; set; } = new List<IFormFile>();
}

public class UpdateProductDto
{
    [Required]
    [FromForm(Name = "ProductName")]
    public string ProductName { get; set; }
    public string? Description { get; set; }
    public bool? Active { get; set; }
    public List<IFormFile>? Images { get; set; }  // Para las nuevas imágenes
    public List<string>? ImagesToRemove { get; set; }  // URLs de las imágenes a eliminar
}

public class SearchProductDto
{
    public string? SearchText { get; set; }
    public bool? Active { get; set; }
}

public class UnitDto
{
    public int UnitId { get; set; }
    public string? UnitName { get; set; }
}

