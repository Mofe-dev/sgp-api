using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using sgp_api.DTO;
using sgp_api.Models;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("overview")]
        public async Task<ActionResult<DashboardDto>> GetDashboardOverview(int? month = null, int? year = null)
        {
            // Usar el mes y año actuales si no se proporcionan parámetros
            var selectedYear = year ?? DateTime.Now.Year;
            var selectedMonth = month ?? DateTime.Now.Month;

            var startDate = new DateTime(selectedYear, selectedMonth, 1);
            var endDate = startDate.AddMonths(1);

            // Obtener el total de órdenes de compra registradas en el mes seleccionado
            var totalOrdersThisMonth = await _context.PurchaseOrders
                .Where(o => o.PurchaseDate >= startDate && o.PurchaseDate < endDate)
                .CountAsync();

            // Obtener el total de órdenes en estado "Pendiente de Aprobación"
            var pendingOrders = await _context.PurchaseOrders
                .Where(o => o.StatusId == 2 && o.PurchaseDate >= startDate && o.PurchaseDate < endDate)
                .CountAsync();

            var dashboardData = new DashboardDto
            {
                TotalOrdersThisMonth = totalOrdersThisMonth,
                PendingOrders = pendingOrders
            };

            return Ok(dashboardData);
        }
    }
}