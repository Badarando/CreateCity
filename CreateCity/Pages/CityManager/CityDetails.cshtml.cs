using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CreateCity.Pages.CityManager
{
    public class CityDetailsModel : PageModel
    {
        public string CityName { get; private set; } = "";
        public void OnGet(string cityName)
        {
            CityName = cityName;
        }
    }
}
