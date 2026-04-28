using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using _392Final.Models;
using _392Final.Services;

namespace _392Final.Pages;

public class CreateModel : PageModel
{
    private readonly ProductService _productService;

    public CreateModel(ProductService productService)
    {
        _productService = productService;
    }

    [BindProperty]
    public ProductInput Input { get; set; } = new();

    public string? Message { get; set; }

    public async Task OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.Name) || string.IsNullOrWhiteSpace(Input.Category))
        {
            Message = "Name and Category are required.";
            return;
        }

        var product = new Product
        {
            Name = Input.Name.Trim(),
            Price = Input.Price,
            Category = Input.Category.Trim(),
            InStock = Input.InStock,
            Discount = Input.Discount
        };

        try
        {
            await _productService.CreateAsync(product);
            Message = "Product created.";
            Input = new ProductInput();
        }
        catch (Exception ex)
        {
            Message = $"Unable to create product. {ex.Message}";
        }
    }

    public class ProductInput
    {
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool InStock { get; set; } = true;
        public double? Discount { get; set; }
    }
}
