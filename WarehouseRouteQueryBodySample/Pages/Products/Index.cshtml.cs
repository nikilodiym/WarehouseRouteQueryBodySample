using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WarehouseRouteQueryBodySample.Pages.Products;

public class Index : PageModel
{

    public List<Product> Products { get; set; } = new();
    
    public void OnGet()
    {
        Products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Apple",
                Price = 100
            },
            new Product
            {
                Id = 2,
                Name = "Banana",
                Price = 200
            }
        };
    }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}