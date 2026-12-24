
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace Task5WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TextAnalysisController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public TextAnalysisController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
    }

    [HttpPost]
    public async Task<IActionResult> Analyze([FromBody] AnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            return BadRequest(new { message = "Text cannot be empty." });

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "http://16.16.104.219/analyze",
                request
            );

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode,
                    new { message = "NLP service returned an error." });

            var result = await response.Content.ReadFromJsonAsync<object>();

            return Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503,
                new { message = "NLP service is unavailable." });
        }
    }
}

public class AnalysisRequest
{
    public string Text { get; set; } = string.Empty;
}
