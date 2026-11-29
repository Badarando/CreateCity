using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CreateCity.Pages
{
    public class IndexModel : PageModel
    {
        public List<string> Cities { get; } = new() { "Rio", "São Paulo", "Brasília" };
        public void OnGet()
        {

        }
    }
}
