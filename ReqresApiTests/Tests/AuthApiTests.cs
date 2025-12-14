using ReqresApiTests.Clients;
using ReqresApiTests.Models;
using System.Net;

namespace ReqresApiTests.Tests;

public class AuthApiTests
{
    private AuthClient _authClient = null!;

    [Before(Test)]
    public void Setup()
    {
        _authClient = new AuthClient();
    }

    [Test]
    public async Task Register_ValidCredentials_ReturnsTokenAndId()
    {
        // Arrange
        var registerRequest = new RegisterRequest
        {
            Email = "eve.holt@reqres.in",
            Password = "pistol"
        };

        // Act
        var response = await _authClient.RegisterAsync(registerRequest);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await Assert.That(response.Data).IsNotNull();
        await Assert.That(response.Data!.Id).IsGreaterThan(0);
        await Assert.That(response.Data.Token).IsNotNull();
    }

    [Test]
    public async Task Register_MissingPassword_ReturnsBadRequest()
    {
        // Arrange
        var registerRequest = new RegisterRequest
        {
            Email = "eve.holt@reqres.in",
            Password = string.Empty
        };

        // Act
        var response = await _authClient.RegisterAsync(registerRequest);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(response.Content).Contains("error");
    }

    [Test]
    public async Task Register_MissingEmail_ReturnsBadRequest()
    {
        // Arrange
        var registerRequest = new RegisterRequest
        {
            Email = string.Empty,
            Password = "password123"
        };

        // Act
        var response = await _authClient.RegisterAsync(registerRequest);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Email = "eve.holt@reqres.in",
            Password = "cityslicka"
        };

        // Act
        var response = await _authClient.LoginAsync(loginRequest);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await Assert.That(response.Data).IsNotNull();
        await Assert.That(response.Data!.Token).IsNotNull();
        await Assert.That(response.Data.Token).IsNotEmpty();
    }

    [Test]
    public async Task Login_MissingPassword_ReturnsBadRequest()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Email = "eve.holt@reqres.in",
            Password = string.Empty
        };

        // Act
        var response = await _authClient.LoginAsync(loginRequest);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(response.Content).Contains("error");
    }

    [Test]
    public async Task Login_MissingEmail_ReturnsBadRequest()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Email = string.Empty,
            Password = "password123"
        };

        // Act
        var response = await _authClient.LoginAsync(loginRequest);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task Login_InvalidUser_ReturnsBadRequest()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Email = "invalid@user.com",
            Password = "password123"
        };

        // Act
        var response = await _authClient.LoginAsync(loginRequest);

        // Assert
        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
    }
}