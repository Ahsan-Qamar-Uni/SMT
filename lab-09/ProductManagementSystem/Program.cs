using ProductManagementSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// MVC services: controllers + views
builder.Services.AddControllersWithViews();

// Repository pattern (Lab 08): controllers ask for the interface
builder.Services.AddScoped<IProductRepository, SqlProductRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Conventional route: /Products/Edit/2 -> ProductsController.Edit(2)
// Default controller changed from Home to Products so the product list opens first
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();