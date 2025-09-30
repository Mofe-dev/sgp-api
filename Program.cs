using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using sgp_api.Models;
using sgp_api.Services;
using sgp_api.Hubs;
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using AspNetCoreRateLimit;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Configura la licencia de EPPlus
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

// Configura la licencia de QuestPDF a Community
QuestPDF.Settings.License = LicenseType.Community;

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SGP API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter JWT with Bearer into field",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});


// Load configuration from appsettings.json
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                     .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

// Add DbContext configuration POSGRESQL
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// SQL SERVER
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddControllers().AddJsonOptions(options =>
//{
//    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
//});

builder.Services.AddControllers();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder.WithOrigins("http://localhost:3000", "https://sgp-felrichdev.azurewebsites.net", "https://sgp-app.vercel.app", "https://api.sgp.vvecm.cloud", "https://api.pre.sgp.vvecm.cloud", "https://app.sgp.vvecm.cloud", "https://app.pre.sgp.vvecm.cloud") // La URL de tu cliente Next.js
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
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddSingleton<BlobService>();
builder.Services.AddSignalR();
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<ISendgridEmailService, SendGridEmailService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// Agrega los servicios necesarios para rate limiting
//builder.Services.AddOptions();
//builder.Services.AddMemoryCache();
//builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
//builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
//builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
//builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
//builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();




var app = builder.Build();



// Usa el middleware de rate limiting
//app.UseWhen(
//    context => !context.Request.Path.StartsWithSegments("/notifications"),
//    appBuilder => appBuilder.UseIpRateLimiting()
//);



/// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    context.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate, max-age=0";
    context.Response.Headers["Pragma"] = "no-cache";
    context.Response.Headers["Expires"] = "0";

    await next();
});

app.UseRouting();
app.UseCors("CorsPolicy");
// Agrega el middleware de la API Key
app.UseMiddleware<ApiKeyMiddleware>();
app.UseAuthentication(); // Si se requiere autenticación
app.UseAuthorization();  // Si se requiere autorización





// Add this line to map controllers
app.MapControllers();

app.MapHub<NotificationHub>("/notifications"); // Ruta para SignalR

app.Run();
