using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using UserProfileApp.Controllers;
using UserProfileApp.Data;
using UserProfileApp.Models;
using Xunit;

namespace UserProfileApp.Tests.Controllers;

public class UserProfilesControllerTests
{
    [Fact]
    public async Task Create_ReturnsValidationError_WhenPasswordTooShort()
    {
        // Arrange
        using var context = CreateContext();
        var controller = new UserProfilesController(context, CreateEnvironment());
        var model = new UserProfileFormModel
        {
            FullName = "Short Password",
            Email = "short@example.com",
            Password = "123"
        };

        // Act
        var result = await controller.Create(model);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(model, viewResult.Model);
        Assert.False(controller.ModelState.IsValid);
        Assert.True(controller.ModelState[nameof(UserProfileFormModel.Password)]?.Errors.Any());
    }

    [Fact]
    public async Task Create_ReturnsValidationError_WhenEmailAlreadyExists()
    {
        // Arrange
        using var context = CreateContext();
        context.UserProfiles.Add(new UserProfile
        {
            FullName = "Existing User",
            Email = "duplicate@example.com",
            PasswordHash = "HASH"
        });
        await context.SaveChangesAsync();

        var controller = new UserProfilesController(context, CreateEnvironment());
        var model = new UserProfileFormModel
        {
            FullName = "New User",
            Email = "duplicate@example.com",
            Password = "Valid123!"
        };

        // Act
        var result = await controller.Create(model);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(model, viewResult.Model);
        Assert.False(controller.ModelState.IsValid);
        Assert.True(controller.ModelState[nameof(UserProfileFormModel.Email)]?.Errors.Any());
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    private static IWebHostEnvironment CreateEnvironment()
    {
        var mock = new Mock<IWebHostEnvironment>();
        mock.SetupGet(e => e.WebRootPath).Returns(Path.GetTempPath());
        return mock.Object;
    }
}

