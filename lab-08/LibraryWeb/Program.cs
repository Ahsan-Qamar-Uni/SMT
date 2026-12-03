using LibraryWeb.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Repository pattern: choose ONE implementation of IBookRepository.
// Option A (default): SQL Server through ADO.NET, one object per web request
// builder.Services.AddScoped<IBookRepository, SqlBookRepository>();

// Option B: in-memory list, no database needed.
// Singleton so the same list is kept between requests.
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();