using CreateCity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace CreateCity.Pages.CityManager
{
    public class CreateCountryModel : PageModel
    {
        public class InputModel
        {
            [Required(ErrorMessage = "Informe o código do país.")]
            [StringLength(2, MinimumLength = 2, 
                ErrorMessage = "O código do país deve ter exatamente 2 caracteres.")]
            public string CountryCode { get; set; } = "";

            [Required(ErrorMessage = "Informe o nome do país.")]
            public string CountryName { get; set; } = "";
          
        }

        [BindProperty]
        public List<InputModel> Inputs { get; set; } = new();

        public List<Country> PaisesCriados { get; } = new();

        public void OnGet()
        {
            for (int i = 0; i < 5; i++)
            {
                Inputs.Add(new InputModel());
            }
        }

        public IActionResult OnPost()
        {
            for (int i = 0; i < Inputs.Count; i++)
            {
                var input = Inputs[i];

                if (string.IsNullOrWhiteSpace(input.CountryName) ||
                    string.IsNullOrWhiteSpace(input.CountryCode))
                {
                    continue;
                }

                char inicialNome = char.ToUpperInvariant(input.CountryName.Trim()[0]);
                char inicialCodigo = char.ToUpperInvariant(input.CountryCode.Trim()[0]);

                if (inicialNome != inicialCodigo)
                {
                    ModelState.AddModelError(
                        $"Inputs[{i}].CountryCode",
                        "O código deve começar com a mesma letra do nome do país.");
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            foreach (var input in Inputs)
            {
                PaisesCriados.Add(new Country
                {
                    CountryName = input.CountryName,
                    CountryCode = input.CountryCode
                });
            }

            return Page();
        }
    }
}
