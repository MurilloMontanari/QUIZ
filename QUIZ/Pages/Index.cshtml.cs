using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class QuizModel : PageModel
{
    [BindProperty]
    public string Q1 { get; set; }
    [BindProperty]
    public string Q2 { get; set; }
    [BindProperty]
    public string Q3 { get; set; }
    [BindProperty]
    public string Q4 { get; set; }

    public string Resultado { get; set; }

    public void OnPost()
    {
        int acertos = 0;

        if (Q1 == "Brasil") acertos++;
        if (Q2 == "Messi") acertos++;
        if (Q3 == "Brasil") acertos++;
        if (Q4 == "São Paulo") acertos++;

        Resultado = $"Você acertou {acertos} de 4 perguntas!";
    }
}
