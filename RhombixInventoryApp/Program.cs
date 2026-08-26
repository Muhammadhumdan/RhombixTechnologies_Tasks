using Microsoft.EntityFrameworkCore;
using RhombixInventoryApp.Components;
using RhombixInventoryApp.Data;
using RhombixInventoryApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Registers AppDbContext so it can be "injected" anywhere in the app.
// Tells EF Core to use SQL Server LocalDB, and creates a database called "InventoryDb".
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=InventoryDb;Trusted_Connection=True;"));

// Makes InventoryService available for injection into any Blazor page
builder.Services.AddScoped<InventoryService>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
