using Azure;
using Azure.AI.OpenAI;
using Microsoft.AspNetCore.Mvc;
using Spring2026_Final_SkyPark.Data;
using Microsoft.EntityFrameworkCore;

public class AiController : Controller
{
    private readonly IConfiguration _config;
    private readonly ApplicationDbContext _db;

    public AiController(IConfiguration config, ApplicationDbContext db)
    {
        _config = config;
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Search(string query)
    {
        var client = new OpenAIClient(
            new Uri(_config["AzureOpenAI:Endpoint"]),
            new AzureKeyCredential(_config["AzureOpenAI:Key"])
        );

        var deployment = _config["AzureOpenAI:DeploymentName"];

        var options = new ChatCompletionsOptions()
        {
            DeploymentName = deployment,
            Messages =
            {
                new ChatRequestSystemMessage("Extract filters"),
                new ChatRequestUserMessage(query)
            }
        };

        var response = await client.GetChatCompletionsAsync(options);

        var aiText = response.Value.Choices[0].Message.Content;
        
        var listings = await _db.ParkingListings
            .Include(p => p.Airport)
            .Where(p => p.IsActive)
            .Take(5)
            .ToListAsync();

        return View("AiResults", listings);
    }
    
    [HttpGet]
    public async Task<IActionResult> SearchAirport(string query)
    {
        var apiKey = _config["ApiKeys:AviationStack"];

        var url = $"https://api.aviationstack.com/v1/airports?access_key={apiKey}&search={query}";

        using var client = new HttpClient();
        var response = await client.GetStringAsync(url);

        return Content(response, "application/json");
    }
}