using RestSharp;
using System.Text.Json;

namespace ReqresApiTests.Clients;

public abstract class BaseClient
{
    protected readonly RestClient _client;
    protected readonly string _baseUrl = "https://reqres.in/api";
    private readonly string _apiKey = "reqres-free-v1";

    protected BaseClient()
    {
        var options = new RestClientOptions(_baseUrl)
        {
            ThrowOnAnyError = false,
            Timeout = TimeSpan.FromMilliseconds(200)
        };
        _client = new RestClient(options);
        _client.AddDefaultHeader("X-API-Key", _apiKey);
    }

    protected async Task<RestResponse<T>> ExecuteAsync<T>(RestRequest request)
    {
        var response = await _client.ExecuteAsync<T>(request);
        return response;
    }

    protected async Task<RestResponse> ExecuteAsync(RestRequest request)
    {
        var response = await _client.ExecuteAsync(request);
        return response;
    }

    protected T? Deserialize<T>(string content)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        return JsonSerializer.Deserialize<T>(content, options);
    }
}