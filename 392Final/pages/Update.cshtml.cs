using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using _392Final.Models;
using _392Final.Services;

namespace _392Final.Pages;

public class UpdateModel : PageModel
{
    private readonly ProductService _productService;

    public UpdateModel(ProductService productService)
    {
        _productService = productService;
    }

    public List<Product> Products { get; private set; } = new();

    [BindProperty]
    public UpdateInput? Input { get; set; }

    public string? Message { get; set; }

    public async Task OnGetAsync(string? id)
    {
        try
        {
            Products = await _productService.GetAllAsync();
        }
        catch (Exception ex)
        {
            Message = $"Unable to load products. {ex.Message}";
            Products = new List<Product>();
            return;
        }

        if (string.IsNullOrWhiteSpace(id))
        {
            return;
        }

        Product? product;
        try
        {
            product = await _productService.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            Message = $"Unable to load selected product. {ex.Message}";
            return;
        }

        if (product is null)
        {
            return;
        }

        Input = new UpdateInput
        {
            Id = product.Id ?? string.Empty,
            Name = product.Name,
            Price = product.Price,
            Category = product.Category,
            InStock = product.InStock,
            Discount = product.Discount
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Input is null || string.IsNullOrWhiteSpace(Input.Id))
        {
            return RedirectToPage();
        }

        try
        {
            await _productService.UpdateAsync(Input.Id, Input.Name, Input.Price, Input.Category, Input.InStock, Input.Discount);
            return RedirectToPage(new { id = Input.Id, updated = true });
        }
        catch (Exception ex)
        {
            Message = $"Unable to update product. {ex.Message}";
            Products = await _productService.GetAllAsync();
            return Page();
        }
    }

    public class UpdateInput
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool InStock { get; set; }
        public double? Discount { get; set; }
    }
}
