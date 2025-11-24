using UserProfileApp.Utilities;
using Xunit;

namespace UserProfileApp.Tests.Utilities;

public class PasswordHelperTests
{
    [Fact]
    public void HashPassword_ReturnsDeterministicHash()
    {
        // Arrange
        var password = "MySecret123!";

        // Act
        var hash1 = PasswordHelper.HashPassword(password);
        var hash2 = PasswordHelper.HashPassword(password);

        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void HashPassword_DoesNotReturnPlainText()
    {
        // Arrange
        var password = "AnotherSecret!";

        // Act
        var hash = PasswordHelper.HashPassword(password);

        // Assert
        Assert.NotEqual(password, hash);
        Assert.True(hash.Length >= 64, "Hash length should be at least 64 hex chars.");
    }
}

