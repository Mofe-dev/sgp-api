using sgp_api.Models;
using sgp_api.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Linq;

namespace sgp_api.Services
{
    public class ProviderServices
    {
        private readonly ApplicationDbContext _context;
        public ProviderServices(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProviderDto>> SearchProvidersAsync(SearchProviderDto searchDto)
        {
            var query = _context.Providers
                .AsQueryable();

            var filters = new List<Expression<Func<Provider, bool>>>();

            if (!string.IsNullOrEmpty(searchDto.SearchText))
            {
                var searchTextLower = searchDto.SearchText.ToLower();
                filters.Add(po => po.Ruc.ToLower().Contains(searchTextLower) || po.ProviderName.ToLower().Contains(searchTextLower));
            }

            foreach (var filter in filters)
            {
                query = query.Where(filter);
            }

            // Ordenamos por providerName
            query = query.OrderBy(p => p.ProviderName);

            return await query.Select(i => new ProviderDto
            {
                ProviderId = i.ProviderId,
                ProviderName = i.ProviderName,
                Ruc = i.Ruc,
                Address = i.Address,
                Email = i.Email,
                Phone = i.Phone,
                Active = i.Active
            }).ToListAsync();
        }

        public async Task<ProviderWithProductsDto?> GetProviderWithProductsAsync(int providerId)
        {
            var provider = await _context.Providers
                .Include(p => p.ProviderProducts)
                    .ThenInclude(pp => pp.Product)
                .Include(p => p.ProviderProducts)
                    .ThenInclude(pp => pp.Unit)
                .Where(p => p.ProviderId == providerId)
                .Select(p => new ProviderWithProductsDto
                {
                    ProviderId = p.ProviderId,
                    ProviderName = p.ProviderName,
                    Ruc = p.Ruc,
                    Address = p.Address,
                    Email = p.Email,
                    Phone = p.Phone,
                    Active = p.Active,
                    Products = p.ProviderProducts.Select(r => new ProviderProductDto
                    {
                        ProviderProductId = r.ProviderProductId,
                        ProductId = r.ProductId ?? 0, // Default value in case of null
                        ProductName = r.Product != null ? r.Product.ProductName : "Unknown Product", // Handle null Product
                        Price = r.Price ?? 0, // Default value in case of null
                        UnitId = r.Unit != null ? r.Unit.UnitId : 0, // Default value in case of null
                        UnitName = r.Unit != null ? r.Unit.UnitName : "No Unit", // Handle null Unit
                        ImageUrls = r.Product != null
                            ? r.Product.Productimages.Select(pi => pi.Imageurl).ToList()
                            : new List<string>() // Handle null Product
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return provider;
        }

        public async Task<bool> AddProviderProductsAsync(ProviderProductRequestDto request)
        {
            var provider = await _context.Providers.FindAsync(request.ProviderId);
            if (provider == null)
            {
                return false; // Proveedor no encontrado
            }

            foreach (var productDto in request.Products)
            {
                var providerProduct = new ProviderProduct
                {
                    ProviderId = request.ProviderId,
                    ProductId = productDto.ProductId,
                    Price = productDto.Price,
                    UnitId = productDto.UnitId
                };

                _context.ProviderProducts.Add(providerProduct);
            }

            await _context.SaveChangesAsync();
            return true; // Indica que los productos fueron añadidos correctamente
        }

        public async Task<bool> UpdateProviderProductsAsync(ProviderProductRequestDto request)
        {
            var provider = await _context.Providers.FindAsync(request.ProviderId);
            if (provider == null)
            {
                return false; // Proveedor no encontrado
            }

            // Recuperar los productos existentes utilizando providerProductId
            var existingProducts = await _context.ProviderProducts
                .Where(pp => request.Products.Select(p => p.ProviderProductId).Contains(pp.ProviderProductId))
                .ToListAsync();

            foreach (var productDto in request.Products)
            {
                // Buscar el producto existente que coincida con el ProviderProductId
                var existingProduct = existingProducts
                    .FirstOrDefault(pp => pp.ProviderProductId == productDto.ProviderProductId);

                if (existingProduct != null)
                {
                    // Actualizar los campos necesarios
                    existingProduct.Price = productDto.Price;
                    existingProduct.UnitId = productDto.UnitId;

                    // Marcar la entidad como modificada
                    _context.ProviderProducts.Update(existingProduct);
                }
            }

            await _context.SaveChangesAsync();
            return true; // Indica que los productos fueron actualizados correctamente
        }

        public async Task<bool> DeleteProviderProductsAsync(ProviderProductRequestDto request)
        {
            var provider = await _context.Providers.FindAsync(request.ProviderId);
            if (provider == null)
            {
                return false; // Proveedor no encontrado
            }

            // Extraer los ProductIds a una lista
            var productIdsToDelete = request.Products.Select(p => p.ProviderProductId).ToList();

            // Obtener los productos que se quieren eliminar
            var productsToDelete = await _context.ProviderProducts
                .Where(pp => pp.ProviderId == request.ProviderId &&
                             productIdsToDelete.Contains(pp.ProviderProductId))
                .ToListAsync();

            if (productsToDelete.Count == 0)
            {
                return false; // No se encontraron productos a eliminar
            }

            // Eliminar los productos
            _context.ProviderProducts.RemoveRange(productsToDelete);

            await _context.SaveChangesAsync();
            return true; // Indica que los productos fueron eliminados correctamente
        }

    }
}

