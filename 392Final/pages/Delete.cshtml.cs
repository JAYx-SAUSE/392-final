using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using _392Final.Models;
using _392Final.Services;

namespace _392Final.Pages;

public class DeleteModel : PageModel
{
    private readonly ProductService _productService;

    public DeleteModel(ProductService productService)
    {
        _productService = productService;
    }

    public List<Product> Products { get; private set; } = new();

    public string? Message { get; set; }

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

    public async Task<IActionResult> OnPostAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToPage();
        }

        try
        {
            await _productService.DeleteAsync(id);
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            Message = $"Unable to delete product. {ex.Message}";
            Products = await _productService.GetAllAsync();
            return Page();
        }
    }
}
