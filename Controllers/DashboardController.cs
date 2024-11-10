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

            // Obtener el total de órdenes aprobadas en el mes seleccionado
            var approvedOrders = await _context.PurchaseOrders
                .Where(o => o.Approved == true && o.PurchaseDate >= startDate && o.PurchaseDate < endDate)
                .CountAsync();

            // Obtener la suma de los montos de órdenes aprobadas en el mes seleccionado
            var totalApprovedAmount = await _context.PurchaseOrders
                .Where(o => o.Approved == true && o.PurchaseDate >= startDate && o.PurchaseDate < endDate)
                .SumAsync(o => o.Amount);


            var dashboardData = new DashboardDto
            {
                TotalOrdersThisMonth = totalOrdersThisMonth,
                PendingOrders = pendingOrders,
                ApprovedOrders = approvedOrders,
                TotalApprovedAmount = totalApprovedAmount
            };

            return Ok(dashboardData);
        }

        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyOrders()
        {
            // Obtener el año actual
            int currentYear = DateTime.Now.Year;

            // Consultar la cantidad de órdenes por mes
            var ordersPerMonth = await _context.PurchaseOrders
                .Where(o => o.PurchaseDate.HasValue && o.PurchaseDate.Value.Year == currentYear)
                .GroupBy(o => o.PurchaseDate.Value.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            // Crear un array de 12 meses con la cantidad de órdenes
            int[] monthlyOrders = new int[12];
            foreach (var order in ordersPerMonth)
            {
                monthlyOrders[order.Month - 1] = order.Count;
            }

            return Ok(monthlyOrders);
        }

        [HttpGet("monthlyInvoices")]
        public async Task<IActionResult> GetMonthlyInvoices()
        {
            // Obtener el año actual
            int currentYear = DateTime.Now.Year;

            // Consultar la cantidad de facturas por mes
            var invoicesPerMonth = await _context.Invoices
                .Where(i => i.InvoiceDate.Year == currentYear)
                .GroupBy(i => i.InvoiceDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            // Crear un array de 12 meses con la cantidad de facturas
            int[] monthlyInvoices = new int[12];
            foreach (var invoice in invoicesPerMonth)
            {
                monthlyInvoices[invoice.Month - 1] = invoice.Count;
            }

            return Ok(monthlyInvoices);
        }


        [HttpGet("invoices/monthly-summary")]
        public async Task<ActionResult> GetMonthlyInvoiceSummary()
        {
            // Inicializar arrays de 12 meses con ceros
            var amountData = Enumerable.Repeat(0m, 12).ToList();
            var balanceData = Enumerable.Repeat(0m, 12).ToList();

            // Agrupar datos por mes y año
            var monthlyData = await _context.Invoices
                .GroupBy(i => new { Month = i.InvoiceDate.Month, Year = i.InvoiceDate.Year })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(i => i.Amount),
                    TotalBalance = g.Sum(i => i.Balance)
                })
                .OrderBy(s => s.Year)
                .ThenBy(s => s.Month)
                .ToListAsync();

            // Rellenar los datos en los arrays de acuerdo con el mes (índice - 1)
            foreach (var data in monthlyData)
            {
                int monthIndex = data.Month - 1; // Convertir mes a índice (0 para enero, 1 para febrero, ...)
                amountData[monthIndex] = data.TotalAmount;
                balanceData[monthIndex] = data.TotalBalance;
            }

            // Formato de respuesta
            var result = new
            {
                amount = amountData,
                balance = balanceData
            };

            return Ok(result);
        }


    }
}