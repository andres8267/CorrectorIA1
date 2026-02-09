using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text;
using System.Text.Json;

public class IndexModel : PageModel
{
    [BindProperty]
    public string Texto { get; set; }

    public string Resultado { get; set; }

    public async Task OnPostAsync()
    {
        var prompt = $"Corrige el siguiente texto académico. " +
                     $"Revisa ortografía, sugiere mejoras y explica los errores:\n\n{Texto}";

        Resultado = await LlamarIA(prompt);
    }

    private async Task<string> LlamarIA(string prompt)
    {
        using var client = new HttpClient();

        client.DefaultRequestHeaders.Add("Authorization",
            "Bearer TU_API_KEY_AQUI");

        var body = new
        {
            model = "gpt-4o-mini",
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(
            "https://api.openai.com/v1/chat/completions", content);

        var result = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(result);
        return doc.RootElement
                  .GetProperty("choices")[0]
                  .GetProperty("message")
                  .GetProperty("content")
                  .GetString();
    }
}

