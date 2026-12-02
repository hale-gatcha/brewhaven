using BrewHaven.Api;
using BrewHaven.Infrastructure.Data;

// Content root = the output folder, so the appsettings files are found no matter how the app is launched.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = args, ContentRootPath = AppContext.BaseDirectory });

// MasterCRM (the shop directory) — set it in appsettings.Development.json (git-ignored) or an environment variable
// ConnectionStrings__MasterCRM. appsettings.json only has an empty placeholder.
// If the app was started without the Development environment (e.g. Visual Studio not using the launch profile),
// still read appsettings.Development.json when the connection string is otherwise missing.
if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("MasterCRM")))
    builder.Configuration.AddJsonFile("appsettings.Development.json", optional: true);
DbHelper.ConfigureMaster(builder.Configuration.GetConnectionString("MasterCRM") ?? "");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Brew Haven API", Version = "v1", Description = "Read-only API over the Brew Haven shop databases. Send the shop code in the X-Tenant header (e.g. TENANTA)." });
    options.OperationFilter<TenantHeaderOperationFilter>();
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseMiddleware<TenantMiddleware>();   // picks the shop database for each request from the X-Tenant header
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
