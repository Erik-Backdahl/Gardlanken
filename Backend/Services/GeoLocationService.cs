using System.Globalization;
using System.Text.Json.Serialization;

public class GeocodingService
{
    private readonly HttpClient _httpClient;

    public GeocodingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        // Nominatim requires a User-Agent header
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Maaker/1.0");
    }

    public async Task<Coordinate> GeocodeAsync(string address)
    {
        var encoded = Uri.EscapeDataString(address);
        var url = $"https://nominatim.openstreetmap.org/search?q={encoded}&format=json&limit=1";

        var response = await _httpClient.GetFromJsonAsync<NominatimResult[]>(url);

        if (response == null || response.Length == 0)
            throw new Exception("Failed to convert city to coordinate, nominatim error");

        return new Coordinate
        {
            Latitude = double.Parse(response[0].Lat, CultureInfo.InvariantCulture),
            Longitude = double.Parse(response[0].Lon, CultureInfo.InvariantCulture)
        };
    }
}

public class NominatimResult
{
    [JsonPropertyName("lat")] public string Lat { get; set; } = "";
    [JsonPropertyName("lon")] public string Lon { get; set; } = "";
}