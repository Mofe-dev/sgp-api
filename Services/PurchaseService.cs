using sgp_api.Models;
using sgp_api.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using sgp_api.Controllers;

namespace sgp_api.Services
{
	public class PurchaseService
	{
		private readonly ApplicationDbContext _context;
        private readonly ILogger<PurchaseService> _logger;

        public PurchaseService(ApplicationDbContext context, ILogger<PurchaseService> logger)
		{
			_context = context;
			_logger = logger;
		}

        public async Task<List<PurchaseDto>> SearchPurchaseOrdersAsync(SearchPurchaseOrderDto searchDto)
        {
            var query = _context.PurchaseOrders
                .Include(i => i.Provider)
                .Include(i => i.Status)
                .Include(i => i.PurchaseOrderProducts) // Incluir productos de la orden
                    .ThenInclude(pop => pop.ProviderProduct) // Incluir el ProviderProduct
                    .ThenInclude(pp => pp.Product) // Incluir el producto
                        .ThenInclude(pi => pi.Productimages) // Incluir imagenes del producto
                .Include(i => i.PurchaseOrderProducts) // Incluir la unidad de medida
                    .ThenInclude(pop => pop.ProviderProduct)
                    .ThenInclude(pp => pp.Unit)
                .AsQueryable();

            var filters = new List<Expression<Func<PurchaseOrder, bool>>>();

            if (searchDto.PurchaseDate.HasValue)
            {
                DateTime startDate = searchDto.PurchaseDate.Value.Date; // Fecha inicial
                DateTime endDate = DateTime.Now.Date.AddDays(1).AddTicks(-1); // Final del día actual
                filters.Add(po => po.PurchaseDate >= startDate && po.PurchaseDate <= endDate);
            }

            // Filtro por statusId
            if (searchDto.StatusId.HasValue)
            {
                filters.Add(po => po.StatusId == searchDto.StatusId.Value);
            }

            // Filtro por providerName usando Contains para búsqueda parcial
            if (!string.IsNullOrEmpty(searchDto.ProviderName))
            {
                filters.Add(po => po.Provider != null && po.Provider.ProviderName.ToLower().Contains(searchDto.ProviderName.ToLower()));
            }

            foreach (var filter in filters)
            {
                query = query.Where(filter);
            }

            _logger.LogInformation($"Final Query: {query.ToQueryString()}");

            return await query.Select(i => new PurchaseDto
            {
                PurchaseOrderId = i.PurchaseOrderId,
                OrderNumber = i.OrderNumber,
                PurchaseDate = i.PurchaseDate,
                Amount = i.Amount,
                StatusId = i.StatusId,
                Status = i.Status != null ? i.Status.StatusName : null,
                ProviderId = i.ProviderId,
                ProviderName = i.Provider != null ? i.Provider.ProviderName : null,
                Notes = i.Notes,
                Approved = i.Approved,
                // Mapeo de los productos comprados a un solo nivel
                PurchaseOrderProducts = i.PurchaseOrderProducts.Select(pop => new PurchaseOrderProductDto
                {
                    ProviderProductId = pop.ProviderProductId,
                    Quantity = pop.Quantity,
                    ProductName = pop.ProviderProduct != null && pop.ProviderProduct.Product != null
                        ? pop.ProviderProduct.Product.ProductName
                        : string.Empty,
                    Price = pop.ProviderProduct != null
                        ? pop.ProviderProduct.Price ?? 0
                        : 0,
                    UnitId = pop.ProviderProduct != null && pop.ProviderProduct.Unit != null
                        ? pop.ProviderProduct.Unit.UnitId
                        : 0,
                    UnitName = pop.ProviderProduct != null && pop.ProviderProduct.Unit != null
                        ? pop.ProviderProduct.Unit.UnitName
                        : string.Empty,
                    // Mapeo de las URLs de las imágenes del producto
                    Productimages = pop.ProviderProduct.Product.Productimages
                .Select(pi => pi.Imageurl)
                .ToList()
                }).ToList()

            }).ToListAsync();
        }

        public async Task<PdfOrderDetailDto> GetPurchaseOrderDetailsAsync(string orderNumber)
        {
            var companyDetail = await _context.Companies.FirstOrDefaultAsync();

            var order = await _context.PurchaseOrders
                .Include(po => po.Provider)
                .Include(po => po.PurchaseOrderProducts)
                    .ThenInclude(pop => pop.ProviderProduct)
                    .ThenInclude(pp => pp.Product)
                .Include(po => po.PurchaseOrderProducts)
                    .ThenInclude(pop => pop.ProviderProduct)
                    .ThenInclude(pp => pp.Unit)
                .Where(po => po.OrderNumber == orderNumber)
                .AsNoTracking()  // Sin seguimiento
                .FirstOrDefaultAsync();

            if (order == null)
            {
                throw new Exception($"Order with number {orderNumber} not found.");
            }

            var orderDetails = new PdfOrderDetailDto
            {
                Name = companyDetail.Name,
                Address = companyDetail.Address,
                Phone = companyDetail.Phone,
                Email = companyDetail.Email,

                ProviderName = order.Provider.ProviderName,
                ProviderAddress = order.Provider.Address,
                ProviderPhone = order.Provider.Phone,
                ProviderEmail = order.Provider.Email,
                Ruc = order.Provider.Ruc,

                OrderNumber = order.OrderNumber,
                PurchaseDate = order.PurchaseDate,
                SubTotal = order.PurchaseOrderProducts.Sum(pop => pop.Quantity * pop.ProviderProduct.Price ?? 0),
                ITBMS = order.PurchaseOrderProducts.Sum(pop => pop.Quantity * pop.ProviderProduct.Price ?? 0) * 0.07M,
                Total = order.PurchaseOrderProducts.Sum(pop => pop.Quantity * pop.ProviderProduct.Price ?? 0) * 1.07M,
                

                Products = order.PurchaseOrderProducts.Select(pop => new PurchaseOrderProductDetailDto
                {
                    ProductName = pop.ProviderProduct.Product.ProductName,
                    Description = pop.ProviderProduct.Product.Description,
                    Quantity = pop.Quantity,
                    Price = pop.ProviderProduct.Price ?? 0,
                    UnitName = pop.ProviderProduct.Unit.UnitName,
                    TotalPrice = (pop.Quantity * pop.ProviderProduct.Price) ?? 0
                }).ToList(),
                Notes = order.Notes

                
            };

            return orderDetails;
        }

    }
}

