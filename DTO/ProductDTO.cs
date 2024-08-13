
namespace sgp_api.DTO;

public class ProductDto
{
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Description { get; set; }
    public bool? Active { get; set; }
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
