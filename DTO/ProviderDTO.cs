using System;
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
        public string? Phone { get; set; }
        public bool? Active { get; set; }
	}
}

