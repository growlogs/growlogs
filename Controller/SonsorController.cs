using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;

[ApiController]
[Route("api/[controller]")]
public class SensorController : ControllerBase
{
    private readonly HttpClient _httpClient = new HttpClient();

    private const string clientId = "ygkwm8asm3cedw4we8rn";
    private const string secret = "c58323847923492a9009f448f4c87082";
    private const string deviceId = "bf778fpw0as4a4g0";

    [HttpGet]
    public async Task<IActionResult> GetSensorData()
    {
        var token = await GetAccessToken();
        if (token == null) return Unauthorized("Token konnte nicht abgerufen werden.");

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("access_token", token);

        var response = await _httpClient.GetAsync($"https://openapi.tuyaeu.com/v1.0/devices/{deviceId}/status");
        var content = await response.Content.ReadAsStringAsync();
        var json = JObject.Parse(content);

        var temp = json["result"]?.FirstOrDefault(d => d["code"]?.ToString() == "va_temperature")?["value"];
        var humidity = json["result"]?.FirstOrDefault(d => d["code"]?.ToString() == "va_humidity")?["value"];

        return Ok(new { temperature = temp, humidity = humidity });
    }

    private async Task<string?> GetAccessToken()
{
    long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    string method = "GET";
    string path = "/v1.0/token?grant_type=1";
    string bodyHash = ComputeSHA256(""); // leerer Body
    string stringToSign = $"{method}\n{bodyHash}\n\n{path}";
    string signStr = clientId + timestamp + stringToSign;
    string sign = ComputeHMACSHA256(signStr, secret);

    var request = new HttpRequestMessage(HttpMethod.Get, $"https://openapi.tuyaeu.com{path}");
    request.Headers.Add("client_id", clientId);
    request.Headers.Add("sign", sign);
    request.Headers.Add("t", timestamp.ToString());
    request.Headers.Add("sign_method", "HMAC-SHA256");

    var response = await _httpClient.SendAsync(request);
    var content = await response.Content.ReadAsStringAsync();
    Console.WriteLine("Token Response: " + content);

    var json = JObject.Parse(content);
    return json["result"]?["access_token"]?.ToString();
}



    private string ComputeSHA256(string rawData)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        var builder = new StringBuilder();
        foreach (var b in bytes)
            builder.Append(b.ToString("x2"));
        return builder.ToString();
    }

    private string ComputeHMACSHA256(string data, string key)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        var builder = new StringBuilder();
        foreach (var b in hash)
            builder.Append(b.ToString("x2"));
        return builder.ToString();
    }
}
