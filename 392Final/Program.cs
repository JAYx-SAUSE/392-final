using _392Final.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.RootDirectory = "/pages";
});
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);
builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

app.UseStaticFiles();
app.MapControllers();
app.MapRazorPages();

app.Run();
