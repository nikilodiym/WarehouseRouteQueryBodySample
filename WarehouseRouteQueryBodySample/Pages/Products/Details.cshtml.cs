using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WarehouseRouteQueryBodySample.Pages.Products;

using System.Text;
public class Details : PageModel
{
    public string? BodyContent { get; set; }
    public Product? Product { get; set; }
    public bool ShowReviews { get; set; }

    public void OnGet()
    {
        var routId = Request.RouteValues["id"];
        var mode = Request.Query["mode"];
        var showReviews = Request.Query["showReviews"];
        
    }
    public async Task OnPost()
    {
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        BodyContent = await reader.ReadToEndAsync();
        var headers = Request.Headers;
    }
}