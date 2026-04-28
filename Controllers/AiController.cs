using Azure;
using Azure.AI.OpenAI;
using Microsoft.AspNetCore.Mvc;
using Spring2026_Final_SkyPark.Data;
using Microsoft.EntityFrameworkCore;
using Spring2026_Final_SkyPark.Models;
using System.Text.Json;

public class AiController : Controller
{
    private static readonly HashSet<string> SupportedAirports = new(StringComparer.OrdinalIgnoreCase)
    {
        "BNA", "HSV", "MEM", "ATL", "BHM", "MSY"
    };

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
        if (string.IsNullOrWhiteSpace(query))
        {
            TempData["Error"] = "Please enter a search prompt.";
            return RedirectToAction("Browse", "ParkingListings");
        }

        var endpoint = _config["AzureOpenAI:Endpoint"];
        var key = _config["AzureOpenAI:Key"];
        var deployment = _config["AzureOpenAI:DeploymentName"];

        if (string.IsNullOrWhiteSpace(endpoint) ||
            string.IsNullOrWhiteSpace(key) ||
            string.IsNullOrWhiteSpace(deployment))
        {
            TempData["Error"] = "Azure OpenAI is not configured. Add AzureOpenAI Endpoint, Key, and DeploymentName.";
            return RedirectToAction("Browse", "ParkingListings");
        }

        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var endpointUri))
        {
            TempData["Error"] = "Azure OpenAI endpoint is invalid. Use a full URL such as https://<resource>.openai.azure.com/.";
            return RedirectToAction("Browse", "ParkingListings");
        }

        var client = new OpenAIClient(
            endpointUri,
            new AzureKeyCredential(key)
        );

        var options = new ChatCompletionsOptions()
        {
            DeploymentName = deployment,
            Messages =
            {
                new ChatRequestSystemMessage("""
Return ONLY valid minified JSON with this exact schema:
{"airport":"BNA|HSV|MEM|ATL|BHM|MSY|null","priceMin":number|null,"priceMax":number|null,"covered":true|false|null,"keyword":"string|null"}
Rules:
- airport must be one of BNA/HSV/MEM/ATL/BHM/MSY or null.
- priceMin and priceMax are numbers or null.
- covered is true/false/null.
- keyword is string or null.
- No markdown, no prose, no code fences, JSON only.
"""),
                new ChatRequestUserMessage(query)
            }
        };

        AiSearchFilters? parsedFilters = null;
        bool parseFailed = false;

        try
        {
            var response = await client.GetChatCompletionsAsync(options);
            var aiText = response.Value.Choices[0].Message.Content ?? "";
            parsedFilters = ParseFilters(aiText);
        }
        catch (RequestFailedException ex)
        {
            TempData["Error"] = $"AI search failed: {ex.Message}";
            return RedirectToAction("Browse", "ParkingListings");
        }
        catch (Exception)
        {
            TempData["Error"] = "AI search failed. Verify your Azure OpenAI settings and try again.";
            return RedirectToAction("Browse", "ParkingListings");
        }

        if (parsedFilters == null)
        {
            parseFailed = true;
            parsedFilters = new AiSearchFilters
            {
                Keyword = query
            };
        }

        var listingsQuery = _db.ParkingListings
            .Include(p => p.Airport)
            .Where(p => p.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(parsedFilters.Airport))
        {
            var airportCode = parsedFilters.Airport.Trim().ToUpperInvariant();
            if (SupportedAirports.Contains(airportCode))
            {
                listingsQuery = listingsQuery.Where(p => p.Airport!.IataCode == airportCode);
            }
        }

        if (parsedFilters.PriceMin.HasValue)
            listingsQuery = listingsQuery.Where(p => p.PricePerDay >= parsedFilters.PriceMin.Value);

        if (parsedFilters.PriceMax.HasValue)
            listingsQuery = listingsQuery.Where(p => p.PricePerDay <= parsedFilters.PriceMax.Value);

        if (parsedFilters.Covered.HasValue)
            listingsQuery = listingsQuery.Where(p => p.IsCovered == parsedFilters.Covered.Value);

        if (!string.IsNullOrWhiteSpace(parsedFilters.Keyword))
        {
            var keyword = parsedFilters.Keyword.Trim();
            listingsQuery = listingsQuery.Where(p =>
                p.Title.Contains(keyword) ||
                p.Description.Contains(keyword) ||
                p.Address.Contains(keyword));
        }

        var listings = await listingsQuery
            .OrderBy(p => p.PricePerDay)
            .ToListAsync();

        var vm = new AiSearchResultViewModel
        {
            Query = query,
            Filters = parsedFilters,
            ParseFailed = parseFailed,
            Results = listings
        };

        return View("AiResults", vm);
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

    private static AiSearchFilters? ParseFilters(string aiText)
    {
        if (string.IsNullOrWhiteSpace(aiText))
            return null;

        var normalized = aiText.Trim();
        if (normalized.StartsWith("```"))
        {
            normalized = normalized
                .Replace("```json", "", StringComparison.OrdinalIgnoreCase)
                .Replace("```", "", StringComparison.OrdinalIgnoreCase)
                .Trim();
        }

        try
        {
            var filters = JsonSerializer.Deserialize<AiSearchFilters>(
                normalized,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (filters == null)
                return null;

            if (!string.IsNullOrWhiteSpace(filters.Airport))
            {
                var code = filters.Airport.Trim().ToUpperInvariant();
                filters.Airport = SupportedAirports.Contains(code) ? code : null;
            }

            if (filters.PriceMin.HasValue && filters.PriceMin < 0)
                filters.PriceMin = null;

            if (filters.PriceMax.HasValue && filters.PriceMax < 0)
                filters.PriceMax = null;

            if (filters.PriceMin.HasValue && filters.PriceMax.HasValue && filters.PriceMin > filters.PriceMax)
            {
                (filters.PriceMin, filters.PriceMax) = (filters.PriceMax, filters.PriceMin);
            }

            if (string.IsNullOrWhiteSpace(filters.Keyword))
                filters.Keyword = null;

            return filters;
        }
        catch (JsonException)
        {
            return null;
        }
    }

}