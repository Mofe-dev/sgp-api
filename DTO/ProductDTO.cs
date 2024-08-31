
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

public class SearchProductDto
{
    public string? SearchText { get; set; }
}

public class UnitDto
{
    public int UnitId { get; set; }
    public string? UnitName { get; set; }
}

