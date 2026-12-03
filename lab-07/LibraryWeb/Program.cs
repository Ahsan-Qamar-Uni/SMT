using LibraryWeb.Data;

var builder = WebApplication.CreateBuilder(args);

// Register services for dependency injection
builder.Services.AddRazorPages();
builder.Services.AddScoped<BookRepository>(); // one repository per web request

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

app.MapRazorPages(); // makes every @page file reachable by URL

app.Run();