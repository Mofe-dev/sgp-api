using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using sgp_api.DTO;


namespace sgp_api.Services
{
    public class PdfService
    {
        public byte[] GeneratePurchaseOrderPdf(PdfOrderDetailDto orderDetails)
        {

            try
            {
                var isProduction = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";
                var logoPath = isProduction
                    ? Path.Combine("/home/site/wwwroot/Images", "vv_logo.png")  // Ruta en Azure
                    : Path.Combine(Directory.GetCurrentDirectory(), "Images", "vv_logo.png");  // Ruta local


                if (!File.Exists(logoPath))
                {
                    throw new FileNotFoundException("Logo not found at the specified path.");
                }

                // Definir el formato de moneda que se quiere usar
                var currencyFormat = new CultureInfo("en-US"); // Para $19.99, como se usa en EE. UU.

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(12));

                        // Encabezado
                        page.Header()
                            .Row(row =>
                            {
                                row.RelativeColumn(1)
                                    .Column(column =>
                                    {
                                        column.Item().Image(logoPath, ImageScaling.FitArea); // Logo
                                    });

                                row.RelativeColumn(2)
                                    .AlignRight()
                                    .Column(column =>
                                    {
                                        column.Item().Text("Orden de compra").SemiBold().FontSize(24).FontColor(Colors.Black);
                                        column.Item().Text($"Orden #.: {orderDetails.OrderNumber}").FontSize(12);
                                        column.Item().Text($"Fecha de la orden: {orderDetails.PurchaseDate?.ToString("MMMM dd, yyyy")}").FontSize(12);
                                    });
                            });

                        // Información del Proveedor y Cliente + Tabla de productos
                        page.Content()
                            .PaddingTop(1, Unit.Centimetre)
                            .Column(column =>
                            {
                                // Información de la empresa
                                column.Item().Row(row =>
                                {
                                    row.RelativeColumn(1)
                                        .Column(column =>
                                        {
                                            column.Item().Text("Generales").Bold().FontSize(14);
                                            column.Item().Text(orderDetails.Name);
                                            column.Item().Text(orderDetails.Address);
                                            column.Item().Text(orderDetails.Phone);
                                            column.Item().Text(orderDetails.Email);

                                        });

                                    row.RelativeColumn(1)
                                        .Column(column =>
                                        {
                                            column.Item().Text("Proveedor").Bold().FontSize(14);
                                            column.Item().Text(orderDetails.ProviderName);
                                            column.Item().Text(orderDetails.ProviderAddress);
                                            column.Item().Text(orderDetails.Ruc);
                                            column.Item().Text(orderDetails.ProviderPhone);
                                            column.Item().Text(orderDetails.ProviderEmail);
                                        });
                                });

                                // Espacio antes de la tabla
                                column.Item().PaddingVertical(10);

                                // Tabla de productos
                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(4);  // Descripción
                                        columns.RelativeColumn(2);  // Cantidad
                                        columns.RelativeColumn(2);  // Cantidad
                                        columns.RelativeColumn(2);  // Precio
                                        columns.RelativeColumn(2);  // Total
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellStyle).Text("Descripción").FontSize(10); ;
                                        header.Cell().Element(CellStyle).Text("Cantidad").FontSize(10).AlignCenter(); ;
                                        header.Cell().Element(CellStyle).Text("Unidad").FontSize(10).AlignCenter(); ;
                                        header.Cell().Element(CellStyle).Text("Precio por unidad").FontSize(10).AlignCenter(); ;
                                        header.Cell().Element(CellStyle).Text("Monto").FontSize(10).AlignCenter(); ;

                                        static IContainer CellStyle(IContainer container)
                                        {
                                            return container.DefaultTextStyle(x => x.SemiBold()).Background(Colors.Grey.Lighten2);
                                        }
                                    });

                                    foreach (var product in orderDetails.Products)
                                    {
                                        table.Cell().Text(product.Description).FontSize(10); ;
                                        table.Cell().Text(product.Quantity.ToString()).FontSize(10).AlignCenter(); ;
                                        table.Cell().Text(product.UnitName.ToString()).FontSize(10).AlignCenter(); ;
                                        table.Cell().Text(product.Price.ToString("C", currencyFormat)).FontSize(10).AlignCenter(); ;
                                        table.Cell().Text(product.TotalPrice.ToString("C", currencyFormat)).FontSize(10).AlignCenter(); ;
                                    }
                                });

                                // Espacio antes de las instrucciones de pago y el resumen
                                column.Item().PaddingVertical(10);

                                // Instrucciones de pago y Resumen
                                column.Item().Row(row =>
                                {
                                    row.RelativeColumn(1)
                                        .Column(column =>
                                        {

                                            column.Item().Text("Notas").Bold().FontSize(14);
                                            column.Item().Text(orderDetails.Notes ?? "Gracias por su compra.");
                                        });

                                    row.RelativeColumn(1)
                                        .AlignRight()
                                        .Column(column =>
                                        {
                                            column.Item().Text("Subtotal: ").AlignRight();
                                            column.Item().Text($"{orderDetails.SubTotal.ToString("C", currencyFormat)}").AlignRight(); // Subtotal con formato de moneda
                                            column.Item().Text("Total: ").Bold().FontSize(14).AlignRight();
                                            column.Item().Text($"{orderDetails.Total.ToString("C", currencyFormat)}").Bold().FontSize(14).AlignRight(); // Total con formato de moneda
                                        });
                                });



                            });

                        // Pie de página
                        page.Footer()
                            .AlignCenter()
                            .Text(text =>
                            {
                                text.Span("Página ");
                                text.CurrentPageNumber();
                                text.Span(" de ");
                                text.TotalPages();
                            });
                    });
                });

                return document.GeneratePdf();

            }
            catch (Exception ex)
            {
                // Registrar el error específico
                throw new Exception($"Error generating PDF: {ex.Message}", ex);

            }

            
        }
    }
}
