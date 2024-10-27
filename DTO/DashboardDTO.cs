namespace sgp_api.DTO
{
    public class DashboardDto
    {
        public int TotalOrdersThisMonth { get; set; }
        public int PendingOrders { get; set; }
        public int ApprovedOrders { get; set; }
        public decimal TotalApprovedAmount { get; set; }
    }
}