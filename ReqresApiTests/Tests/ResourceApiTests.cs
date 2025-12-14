using ReqresApiTests.Clients;
using System.Net;

namespace ReqresApiTests.Tests;

public class ResourceApiTests
{
    private ResourceClient _resourceClient = null!;

    [Before(Test)]
    public void Setup()
    {
        _resourceClient = new ResourceClient();
    }

    [Test]
    public async Task ListResources_FirstPage_ReturnsCorrectData()
    {
        // Act
        var response = await _resourceClient.GetListResourcesAsync(1);

        // Assert
        await Assert.That(response.Page).IsEqualTo(1);
        await Assert.That(response.PerPage).IsEqualTo(6);
        await Assert.That(response.Total).IsGreaterThan(0);
        await Assert.That(response.Data.Count).IsGreaterThan(0);
        await Assert.That(response.Data[0].Name).IsNotNull();
        await Assert.That(response.Data[0].Color).IsNotNull();
    }

    [Test]
    public async Task ListResources_SecondPage_ReturnsCorrectPageNumber()
    {
        // Act
        var response = await _resourceClient.GetListResourcesAsync(2);

        // Assert
        await Assert.That(response.Page).IsEqualTo(2);
        // await Assert.That(response.Data).HasMessageEqualTo(2);
    }

    [Test]
    public async Task GetResource_ValidId_ReturnsResourceSuccessfully()
    {
        // Act
        var response = await _resourceClient.GetResourceAsync(2);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await Assert.That(response.Data).IsNotNull();
        await Assert.That(response.Data!.Data).IsNotNull();
        await Assert.That(response.Data.Data!.Id).IsEqualTo(2);
        await Assert.That(response.Data.Data.Name).IsNotNull();
        await Assert.That(response.Data.Data.Year).IsGreaterThan(0);
        await Assert.That(response.Data.Data.Color).IsNotNull();
        await Assert.That(response.Data.Data.PantoneValue).IsNotNull();
    }

    [Test]
    public async Task GetResource_NonExistentId_ReturnsNotFound()
    {
        // Act
        var response = await _resourceClient.GetResourceAsync(999);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task ListResources_VerifyAllResourcesHaveRequiredFields()
    {
        // Act
        var response = await _resourceClient.GetListResourcesAsync(1);

        // Assert
        // await Assert.That(response.Data).IsNotEmpty();

        foreach (var resource in response.Data)
        {
            await Assert.That(resource.Id).IsGreaterThan(0);
            await Assert.That(resource.Name).IsNotNull();
            await Assert.That(resource.Year).IsGreaterThan(1900);
            await Assert.That(resource.Color).IsNotNull();
        }
    }
}