using RadzendDemo.Components;
using RadzendDemo.Services;
using Radzen;
using Stimulsoft.Report.Blazor;
using Stimulsoft.Report;
using Stimulsoft.Base;
using RadzendDemo.Data;
using Microsoft.EntityFrameworkCore;
using RadzendDemo.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options => { options.DetailedErrors = true; });

// Add Blazor Server with circuit options to prevent SignalR disconnection errors
builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(options =>
    {
        options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(5);
        options.JSInteropDefaultCallTimeout = TimeSpan.FromSeconds(60);
        options.DisconnectedCircuitMaxRetained = 100;
    })
    .AddHubOptions(options =>
    {
        options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
        options.HandshakeTimeout = TimeSpan.FromSeconds(30);
        options.KeepAliveInterval = TimeSpan.FromSeconds(15);
        options.MaximumReceiveMessageSize = 128 * 1024; // 128 KB
    });

// Add Radzen services
builder.Services.AddRadzenComponents();

// Add Stimulsoft services
// Note: Using trial version - you'll need to set your actual license key for production
// StiLicense.Key = "YOUR_LICENSE_KEY_HERE";

// Add custom services
builder.Services.AddScoped<ReportService>();

builder.Services.AddDbContext<ApplicationDbContext>(Options => Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Disable HTTPS redirection in development to avoid asset load aborts
// when running on a custom HTTP port without a matching HTTPS endpoint.
// Re-enable for production scenarios.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Serve static files from wwwroot (fonts, custom JS) in addition to package assets
app.UseStaticFiles();


app.UseAntiforgery();

// Serve static web assets from referenced packages (e.g., Radzen.Blazor under _content)
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
