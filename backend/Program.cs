using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// QuestPDF license configuration for local development and community use
QuestPDF.Settings.License = LicenseType.Community;

// 1. Tell C# you are building data controllers (APIs)
builder.Services.AddControllers();

// 1.a Register report generator service
builder.Services.AddScoped<backend.Reports.IReportService, backend.Reports.ReportService>();

// 1.b Register authentication service
builder.Services.AddScoped<backend.Auth.IAuthService, backend.Auth.AuthService>();

// 2. Open up permissions so your local browser doesn't block incoming data
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        // Allow development requests from local frontend servers and file:// pages.
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 3. Activate routing, security checkpoints, and permissions
app.UseRouting();
app.UseCors("AllowFrontend");
app.UseAuthorization();

// 4. Map requests to your upcoming controller folders
app.MapControllers();

app.Run();