using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace CreateCity.Pages.CityManager
{
    public class CreateCityModel : PageModel
    {
        public class InputModel
        {
            [Required(ErrorMessage = "Informe o nome da cidade.")]
            [MinLength(3, ErrorMessage = "O nome da cidade deve ter pelo menos 3 caracteres.")]
            public string CityName { get; set; } = "";
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();
        public string Mensagem { get; private set; } = "";
        public void OnGet()
        {
        }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Mensagem = $"Cidade recebida: {Input.CityName}";
            return Page();
        }
    }
}
