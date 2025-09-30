
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sgp_api.Models;
using sgp_api.DTO;
using sgp_api.Services;
using Microsoft.AspNetCore.SignalR;
using sgp_api.Hubs;
using Microsoft.EntityFrameworkCore.Storage;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseController(ApplicationDbContext context, BlobService blobService, PurchaseService purchaseService, ILogger<PurchaseController> logger, IHubContext<NotificationHub> hubContext, PdfService pdfService, IEmailService emailService) : ControllerBase
    {
        private readonly ApplicationDbContext _context = context;
        private readonly PurchaseService _purchaseService = purchaseService;
        private readonly ILogger<PurchaseController> _logger = logger;
        private readonly IHubContext<NotificationHub> _hubContext = hubContext;
        private readonly PdfService _pdfService = pdfService;
        private readonly IEmailService _emailService = emailService;
        private readonly BlobService _blobService = blobService;

        [Route("Search")]
        [HttpPost]
        public async Task<ActionResult<IEnumerable<PurchaseOrder>>> SearchPurchaseOrders([FromBody] SearchPurchaseOrderDto searchDto)
        {
            var pOrders = await _purchaseService.SearchPurchaseOrdersAsync(searchDto);

            return Ok(pOrders);

        }

        [Route("GetPurchaseStatus")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseStatus>>> GetPurchaseStatus()
        {
            var pStatus = await _context.PurchaseStatuses.ToListAsync();

            return pStatus;
        }

        [HttpPost]
        public async Task<ActionResult> PostOrder([FromBody] PurchaseOrder order)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _logger.LogInformation("Executing PostOrder() method");

                // Validar la existencia del proveedor
                var provider = await _context.Providers.FindAsync(order.ProviderId);
                if (provider == null)
                {
                    return NotFound($"Provider with ID {order.ProviderId} not found.");
                }

                // Validar si hay productos en la orden
                if (order.PurchaseOrderProducts == null || !order.PurchaseOrderProducts.Any())
                {
                    return BadRequest("At least one product is required.");
                }

                // Calcular el subtotal de la orden
                decimal subtotal = 0;
                foreach (var purchaseOrderProduct in order.PurchaseOrderProducts)
                {
                    // Buscar la relación entre el proveedor y el producto utilizando ProviderProductId
                    var providerProduct = await _context.ProviderProducts
                        .FirstOrDefaultAsync(pp => pp.ProviderProductId == purchaseOrderProduct.ProviderProductId);

                    if (providerProduct == null)
                    {
                        return NotFound($"No provider-product relationship found for ProviderProduct ID {purchaseOrderProduct.ProviderProductId}.");
                    }

                    // Asegurarse de que el precio existe
                    if (providerProduct.Price == null)
                    {
                        return BadRequest($"Price for ProviderProduct ID {purchaseOrderProduct.ProviderProductId} is missing.");
                    }

                    // Calcular subtotal por producto
                    subtotal += purchaseOrderProduct.Quantity * providerProduct.Price.Value;

                    // Asignar el producto de proveedor a la orden de compra
                    purchaseOrderProduct.ProviderProduct = providerProduct;

                    // Asignar la referencia a PurchaseOrder
                    purchaseOrderProduct.PurchaseOrder = order;
                }

                // Calcular el impuesto y el total
                decimal tax = subtotal * 0.07m; // 7% de impuesto
                decimal totalAmount = subtotal + tax;

                // Asignar el total calculado a la orden
                order.Amount = totalAmount;

                // Guardar la orden de compra
                _context.PurchaseOrders.Add(order);
                await _context.SaveChangesAsync();

                // Confirmar la transacción
                await transaction.CommitAsync();

                // Mapear la entidad `PurchaseOrder` a `PurchaseOrderDto`
#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.
                var purchaseOrderDto = new PurchaseOrderDto
                {
                    PurchaseOrderId = order.PurchaseOrderId,
                    PurchaseDate = order.PurchaseDate,
                    Amount = order.Amount,
                    ProviderId = order.ProviderId,
                    Notes = order.Notes,
                    Approved = order.Approved,
                    PurchaseOrderProducts = order.PurchaseOrderProducts.Select(p => new PurchaseOrderProductDto
                    {
                        ProviderProductId = p.ProviderProductId,
                        Quantity = p.Quantity
                    }).ToList()
                };
#pragma warning restore CS8619 // Nullability of reference types in value doesn't match target type.

                _logger.LogInformation("Order created successfully.");

                // Enviar notificación a los administradores
                string notificationMessage = $"Orden registrada - {order.Provider.ProviderName}, a las {DateTime.Now.ToShortTimeString()}";

                await _hubContext.Clients.Group("Supervisor").SendAsync("ReceiveNotification", notificationMessage);
                _logger.LogInformation($"Notificación enviada a los supervisores: {notificationMessage}");

                // Enviar actualización al dashboard
                //await _hubContext.Clients.All.SendAsync("ReceiveOrderUpdate", purchaseOrderDto);
                _logger.LogInformation($"Actualización enviada al dashboard: {order}");

                // Devolver el DTO en lugar de la entidad
                return Ok(purchaseOrderDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating order: {ex.Message}");
                await transaction.RollbackAsync();
                return StatusCode(500, "An error occurred while creating the order.");
            }
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult<PurchaseOrderDetailsDto>> GetPurchaseOrderDetails(int id)
        {
            // Buscar la orden de compra por ID
            var purchaseOrder = await _context.PurchaseOrders
                .Include(po => po.Provider)
                .Include(po => po.PurchaseOrderProducts)
                    .ThenInclude(pop => pop.ProviderProduct)
                        .ThenInclude(pp => pp.Product)
                    .Include(po => po.PurchaseOrderProducts)
                        .ThenInclude(pop => pop.ProviderProduct)
                            .ThenInclude(pp => pp.Unit)
                .FirstOrDefaultAsync(po => po.PurchaseOrderId == id);

            // Verificar si la orden de compra no existe
            if (purchaseOrder == null)
            {
                return NotFound($"Order with ID {id} not found.");
            }

            // Calcular subtotal y total con impuesto
            var subtotal = purchaseOrder.PurchaseOrderProducts
                .Where(pop => pop.ProviderProduct != null && pop.ProviderProduct.Price != null)
                .Sum(pop => pop.Quantity * pop.ProviderProduct.Price.Value);

            var tax = subtotal * 0.07m; // Calcular el 7% del subtotal
            var total = subtotal + tax;

            var balance = 0.0m;

            // Sacamos el balance de la orden de compra
            var lastInvoice = await _context.Invoices
                            .Where(i => i.PurchaseOrderId == id)
                            .OrderByDescending(i => i.InvoiceId) // O usa InvoiceId si es autoincremental
                            .FirstOrDefaultAsync();

            if (lastInvoice == null)
            {
                balance = purchaseOrder.Amount;
            }
            else
            {
                balance = lastInvoice.Balance;
            }

            // Determinar si alguna factura tiene statusId = 1
            bool isFullyPaid = await _context.Invoices
                .AnyAsync(i => i.PurchaseOrderId == id && i.StatusId == 1);

            // Mapear la orden de compra a un DTO
            var orderDetailsDto = new PurchaseOrderDetailsDto
            {
                OrderNumber = purchaseOrder.OrderNumber,
                PurchaseDate = purchaseOrder.PurchaseDate,
                Notes = purchaseOrder.Notes,
                Subtotal = subtotal,
                Tax = tax,
                TotalAmount = total,
                Balance = balance,
                IsFullyPaid = isFullyPaid,
                ProviderName = purchaseOrder.Provider?.ProviderName ?? "N/A",
                ProviderRuc = purchaseOrder.Provider?.Ruc ?? "N/A",
                Products = purchaseOrder.PurchaseOrderProducts.Select(pop => new PurchaseOrderProductDto
                {
                    ProductName = pop.ProviderProduct?.Product?.ProductName ?? "N/A",
                    Quantity = pop.Quantity,
                    Price = pop.ProviderProduct?.Price ?? 0m,
                    TotalPrice = pop.Quantity * (pop.ProviderProduct?.Price ?? 0m), // Calcular el total por producto
                    UnitName = pop.ProviderProduct.Unit.UnitName ?? "N/A"
                }).ToList()
            };

            return Ok(orderDetailsDto);
        }


        [HttpPost("{id}/approve")]
        public async Task<ActionResult> ApproveOrder(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Buscar la orden de compra
                var order = await _context.PurchaseOrders
                    .FirstOrDefaultAsync(o => o.PurchaseOrderId == id);

                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found.");
                }

                // Validar si ya está aprobada
                if (order.Approved == true)
                {
                    return BadRequest("Order is already approved.");
                }

                // Marcar la orden como aprobada
                order.Approved = true;

                // Guardar los cambios
                try
                {
                    await _context.SaveChangesAsync(); // Esto disparará el trigger en la base de datos
                }
                catch (DbUpdateException dbEx)
                {
                    _logger.LogError($"Database error while saving changes: {dbEx.Message}");
                    await transaction.RollbackAsync();
                    return StatusCode(500, new { message = "Failed to update order in the database." });
                }

                // Confirmar la transacción
                try
                {
                    await transaction.CommitAsync();
                }
                catch (Exception commitEx)
                {
                    _logger.LogError($"Error committing transaction: {commitEx.Message}");
                    return StatusCode(500, new { message = "Failed to commit the transaction." });
                }

                var updatedOrder = await _context.PurchaseOrders
                    .AsNoTracking()  // Sin seguimiento
                    .FirstOrDefaultAsync(o => o.PurchaseOrderId == id);

                // Obtener la información completa de la orden
                var orderDetails = await _purchaseService.GetPurchaseOrderDetailsAsync(updatedOrder.OrderNumber);
                if (orderDetails == null)
                {
                    _logger.LogWarning($"Failed to retrieve order details for OrderNumber {updatedOrder.OrderNumber}.");
                    return StatusCode(500, new { message = "Failed to retrieve order details." });
                }

                var message = "Order approved without email sent successfully.";


                if (orderDetails.ProviderEmail?.Length > 0)
                {
                    // Generar el PDF con los detalles de la orden
                    byte[] pdfAttachment;
                    try
                    {
                        // Obtener el logo como un arreglo de bytes desde Azure Blob Storage
                        byte[] logoBytes = await _blobService.GetBlobAsync("company", "vv_logo.png");
                        pdfAttachment = _pdfService.GeneratePurchaseOrderPdf(orderDetails, logoBytes);
                    }
                    catch (Exception pdfEx)
                    {
                        _logger.LogError($"Error generating PDF for OrderNumber {updatedOrder.OrderNumber}. Details: {pdfEx}");
                        return StatusCode(500, new { message = "Failed to generate PDF for the order.", error = pdfEx.Message });
                    }

                    // Enviar el correo con el PDF adjunto
                    try
                    {
                        var response = await _emailService.SendOrderApprovalEmailAsync(
                            orderDetails.ProviderEmail,
                            orderDetails.ProviderName,
                            updatedOrder.OrderNumber,
                            pdfAttachment
                        );
                        if (response is not OkResult)
                        {
                            _logger.LogWarning($"Failed to send approval email for OrderNumber {updatedOrder.OrderNumber}.");
                            return StatusCode(500, new { message = "Failed to send approval email." });
                        }
                    }
                    catch (Exception emailEx)
                    {
                        _logger.LogError($"Error sending email for OrderNumber {updatedOrder.OrderNumber}: {emailEx.Message}");
                        return StatusCode(500, new { message = "Failed to send approval email." });
                    }

                    message = "Order approved and email sent successfully.";
                }

                _logger.LogInformation($"Order {updatedOrder.OrderNumber} approved and email sent successfully.");
                return Ok(new { message, orderNumber = updatedOrder.OrderNumber });

            }
            catch (Exception ex)
            {
                // Solo intentar hacer rollback si la transacción no ha sido completada
                if (transaction.GetDbTransaction()?.Connection != null)
                {
                    await transaction.RollbackAsync();
                }
                _logger.LogError($"Error approving order: {ex.Message}");
                return StatusCode(500, "An error occurred while approving the order.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteOrder(int id)
        {
            try
            {
                // Buscar la orden de compra por ID
                var order = await _context.PurchaseOrders
                    .FirstOrDefaultAsync(o => o.PurchaseOrderId == id);

                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found.");
                }

                // Verificar si el estado es "Pendiente en aprobación" (status_id = 1)
                if (order.StatusId == 1)
                {
                    return BadRequest("Solo las ordenes de compra con el estado 'Pendiente en aprobación' pueden ser eliminadas.");
                }

                // Eliminar la orden de compra
                _context.PurchaseOrders.Remove(order);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Orden de compra borrada." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting order: {ex.Message}");
                return StatusCode(500, "An error occurred while deleting the order.");
            }
        }

    }
}

