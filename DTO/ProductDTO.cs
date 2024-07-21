
namespace sgp_api.DTO;

public class ProductDto
{
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? UnitName { get; set; }
}

public class UnitDto
{
    public int UnitId { get; set; }
    public string? UnitName { get; set; }
}
