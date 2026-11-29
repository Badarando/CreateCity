using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CreateCity.Pages;

public class SaveNoteModel : PageModel
{
    private readonly IWebHostEnvironment _environment;

    public SaveNoteModel(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public class InputModel
    {
        [Required(ErrorMessage = "Digite um texto para salvar.")]
        public string Content { get; set; } = "";
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? NomeArquivo { get; private set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var pasta = Path.Combine(_environment.WebRootPath, "files");
        Directory.CreateDirectory(pasta);

        var nome = $"note-{DateTime.UtcNow:yyyyMMdd-HHmmss-fffffff}.txt";
        var caminho = Path.Combine(pasta, nome);

        await System.IO.File.WriteAllTextAsync(caminho, Input.Content);

        NomeArquivo = nome;
        return Page();
    }
}