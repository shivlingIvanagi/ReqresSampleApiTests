using ReqresApiTests.Models;
using RestSharp;

namespace ReqresApiTests.Clients;

public class AuthClient : BaseClient
{
    public async Task<RestResponse<RegisterResponse>> RegisterAsync(RegisterRequest registerRequest)
    {
        var request = new RestRequest("/register", Method.Post);
        request.AddJsonBody(registerRequest);

        return await ExecuteAsync<RegisterResponse>(request);
    }

    public async Task<RestResponse<LoginResponse>> LoginAsync(LoginRequest loginRequest)
    {
        var request = new RestRequest("/login", Method.Post);
        request.AddJsonBody(loginRequest);

        return await ExecuteAsync<LoginResponse>(request);
    }
}