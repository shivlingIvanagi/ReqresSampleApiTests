using ReqresApiTests.Models;
using RestSharp;

namespace ReqresApiTests.Clients;

public class UserClient : BaseClient
{
    public async Task<ListUsersResponse> GetListUsersAsync(int page = 1)
    {
        var request = new RestRequest("/users");
        request.AddQueryParameter("page", page.ToString());

        var response = await ExecuteAsync<ListUsersResponse>(request);
        return response.Data ?? new ListUsersResponse();
    }

    public async Task<RestResponse<UserResponse>> GetUserAsync(int id)
    {
        var request = new RestRequest($"/users/{id}");
        return await ExecuteAsync<UserResponse>(request);
    }

    public async Task<User> CreateUserAsync(CreateUserRequest userRequest)
    {
        var request = new RestRequest("/users", Method.Post);
        request.AddJsonBody(userRequest);

        var response = await ExecuteAsync<User>(request);
        return response.Data ?? new User();
    }

    public async Task<User> UpdateUserAsync(int id, UpdateUserRequest userRequest)
    {
        var request = new RestRequest($"/users/{id}", Method.Put);
        request.AddJsonBody(userRequest);

        var response = await ExecuteAsync<User>(request);
        return response.Data ?? new User();
    }

    public async Task<User> PatchUserAsync(int id, UpdateUserRequest userRequest)
    {
        var request = new RestRequest($"/users/{id}", Method.Patch);
        request.AddJsonBody(userRequest);

        var response = await ExecuteAsync<User>(request);
        return response.Data ?? new User();
    }

    public async Task<RestResponse> DeleteUserAsync(int id)
    {
        var request = new RestRequest($"/users/{id}", Method.Delete);
        return await ExecuteAsync(request);
    }
}