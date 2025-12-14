using ReqresApiTests.Models;
using RestSharp;

namespace ReqresApiTests.Clients;

public class ResourceClient : BaseClient
{
    public async Task<ListResourcesResponse> GetListResourcesAsync(int page = 1)
    {
        var request = new RestRequest("/unknown");
        request.AddQueryParameter("page", page.ToString());

        var response = await ExecuteAsync<ListResourcesResponse>(request);
        return response.Data ?? new ListResourcesResponse();
    }

    public async Task<RestResponse<ResourceResponse>> GetResourceAsync(int id)
    {
        var request = new RestRequest($"/unknown/{id}");
        return await ExecuteAsync<ResourceResponse>(request);
    }
}