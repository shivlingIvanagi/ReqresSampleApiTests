using ReqresApiTests.Clients;
using ReqresApiTests.Models;
using System.Net;

namespace ReqresApiTests.Tests;

public class UserApiTests
{
    private UserClient _userClient = null!;

    [Before(Test)]
    public void Setup()
    {
        _userClient = new UserClient();
    }

    [Test]
    public async Task ListUsers_FirstPage_ReturnsCorrectData()
    {
        // Act
        var response = await _userClient.GetListUsersAsync(1);

        // Assert
        await Assert.That(response.Page).IsEqualTo(1);
        await Assert.That(response.PerPage).IsEqualTo(6);
        await Assert.That(response.Total).IsGreaterThan(0);
        await Assert.That(response.Data.Count).IsEqualTo(6);
        await Assert.That(response.Data[0].Email).IsNotNull();
    }

    [Test]
    public async Task ListUsers_SecondPage_ReturnsCorrectPageNumber()
    {
        // Act
        var response = await _userClient.GetListUsersAsync(2);

        // Assert
        await Assert.That(response.Page).IsEqualTo(2);
        await Assert.That(response.TotalPages).IsGreaterThanOrEqualTo(2);
        // await Assert.That(response.Data).IsNotEmpty();
    }

    [Test]
    public async Task GetUser_ValidId_ReturnsUserSuccessfully()
    {
        // Act
        var response = await _userClient.GetUserAsync(2);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await Assert.That(response.Data).IsNotNull();
        await Assert.That(response.Data!.Data).IsNotNull();
        await Assert.That(response.Data.Data!.Id).IsEqualTo(2);
        await Assert.That(response.Data.Data.Email).Contains("@reqres.in");
        await Assert.That(response.Data.Data.FirstName).IsNotNull();
        await Assert.That(response.Data.Data.LastName).IsNotNull();
        await Assert.That(response.Data.Data.Avatar).IsNotNull();
    }

    [Test]
    public async Task GetUser_NonExistentId_ReturnsNotFound()
    {
        // Act
        var response = await _userClient.GetUserAsync(999);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task CreateUser_ValidData_ReturnsCreatedUser()
    {
        // Arrange
        var newUser = new CreateUserRequest
        {
            Name = "John Doe",
            Job = "QA Engineer"
        };

        // Act
        var createdUser = await _userClient.CreateUserAsync(newUser);

        // Assert
        await Assert.That(createdUser.Name).IsEqualTo("John Doe");
        await Assert.That(createdUser.Job).IsEqualTo("QA Engineer");
        await Assert.That(createdUser.Id).IsGreaterThan(0);
        await Assert.That(createdUser.CreatedAt).IsNotNull();
    }

    [Test]
    public async Task UpdateUser_ValidData_ReturnsUpdatedUser()
    {
        // Arrange
        var updateRequest = new UpdateUserRequest
        {
            Name = "Jane Smith",
            Job = "Senior Developer"
        };

        // Act
        var updatedUser = await _userClient.UpdateUserAsync(2, updateRequest);

        // Assert
        await Assert.That(updatedUser.Name).IsEqualTo("Jane Smith");
        await Assert.That(updatedUser.Job).IsEqualTo("Senior Developer");
        await Assert.That(updatedUser.UpdatedAt).IsNotNull();
    }

    [Test]
    public async Task PatchUser_ValidData_ReturnsUpdatedUser()
    {
        // Arrange
        var patchRequest = new UpdateUserRequest
        {
            Job = "Team Lead"
        };

        // Act
        var updatedUser = await _userClient.PatchUserAsync(2, patchRequest);

        // Assert
        await Assert.That(updatedUser.Job).IsEqualTo("Team Lead");
        await Assert.That(updatedUser.UpdatedAt).IsNotNull();
    }

    [Test]
    public async Task DeleteUser_ValidId_ReturnsNoContent()
    {
        // Act
        var response = await _userClient.DeleteUserAsync(2);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.NoContent);
    }

    [Test]
    public async Task GetUser_DelayedResponse_CompletesSuccessfully()
    {
        // This endpoint adds a 3 second delay
        // Act
        var response = await _userClient.GetUserAsync(1);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await Assert.That(response.Data).IsNotNull();
    }
}