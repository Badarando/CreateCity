using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CreateCity.Pages;

public class ReadNotesModel : PageModel
{
    private readonly IWebHostEnvironment _environment;

    public ReadNotesModel(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public List<string> Arquivos { get; } = new();
    public string? NomeSelecionado { get; private set; }
    public string? Conteudo { get; private set; }

    public async Task<IActionResult> OnGetAsync(string? arquivo)
    {
        var pasta = Path.Combine(_environment.WebRootPath, "files");

        if (Directory.Exists(pasta))
        {
            foreach (var caminho in Directory.EnumerateFiles(pasta, "*.txt"))
            {
                Arquivos.Add(Path.GetFileName(caminho));
            }
        }

        if (arquivo == null)
        {
            return Page();
        }

        if (!Arquivos.Contains(arquivo))
        {
            return NotFound();
        }

        var caminhoSelecionado = Path.Combine(pasta, arquivo);
        Conteudo = await System.IO.File.ReadAllTextAsync(caminhoSelecionado);
        NomeSelecionado = arquivo;

        return Page();
    }
}