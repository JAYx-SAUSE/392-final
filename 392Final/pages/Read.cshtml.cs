using Microsoft.AspNetCore.Mvc.RazorPages;
using _392Final.Models;
using _392Final.Services;

namespace _392Final.Pages;

public class ReadModel : PageModel
{
    private readonly ProductService _productService;

    public ReadModel(ProductService productService)
    {
        _productService = productService;
    }

    public List<Product> Products { get; private set; } = new();

    public string? Message { get; private set; }

    public async Task OnGetAsync()
    {
        try
        {
            Products = await _productService.GetAllAsync();
        }
        catch (Exception ex)
        {
            Message = $"Unable to load products. {ex.Message}";
            Products = new List<Product>();
        }
    }
}
