using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using sgp_api.Models;
using sgp_api.Services;
using sgp_api.Hubs;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Configura la licencia de EPPlus
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

// Configura la licencia de QuestPDF a Community
QuestPDF.Settings.License = LicenseType.Community;

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Load configuration from appsettings.json
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                     .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

// Add DbContext configuration POSGRESQL
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// SQL SERVER
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder.WithOrigins("http://localhost:3000") // La URL de tu cliente Next.js
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();
    });
});



// Add services
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<PurchaseService>();
builder.Services.AddScoped<InvoiceServices>();
builder.Services.AddScoped<ProviderServices>();
builder.Services.AddScoped<IGraphService, GraphService>();
builder.Services.AddScoped<IEmailService,EmailService>();
builder.Services.AddSingleton<BlobService>();
builder.Services.AddSignalR();
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<ISendgridEmailService, SendGridEmailService>();




var app = builder.Build();

/// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Hello world comment test
}

//app.UseHttpsRedirection();

app.UseRouting(); // Asegúrate de que UseRouting esté antes de UseCors

app.UseCors("CorsPolicy");

app.UseAuthorization(); // Si estás utilizando autorización

// Add this line to map controllers
app.MapControllers();

app.MapHub<NotificationHub>("/notifications"); // Ruta para SignalR

app.Run();
