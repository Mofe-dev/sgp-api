using System;
using sgp_api.Models;

namespace sgp_api.DTO
{
    public class SearchProviderDto
    {
        public string? SearchText { get; set; }
    }

    public class ProviderDto
	{
		public int? ProviderId { get; set; }
        public string? ProviderName { get; set; }
        public string? Ruc { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool? Active { get; set; }
	}

    public class ProviderWithProductsDto
    {
        public int ProviderId { get; set; }
        public string? ProviderName { get; set; }
        public string? Ruc { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool? Active { get; set; }
        public List<ProviderProductDto> Products { get; set; } = new List<ProviderProductDto>();
    }

    public class ProviderProductDto
    {
        public int ProviderProductId { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal? Price { get; set; }
        public int UnitId { get; set; }
        public string? UnitName { get; set; } // Assuming UnitName is the name of the MeasurementUnit
        public List<string>? ImageUrls { get; set; } // Agregar esta propiedad para las imágenes

    }

    public class ProviderProductRequestDto
    {
        public int ProviderId { get; set; }
        public List<ProviderProductDto> Products { get; set; } = new List<ProviderProductDto>();
    }

}

