namespace SampleRepo.Tests;

using Xunit;
using FluentAssertions;
using Moq;
using Microsoft.EntityFrameworkCore;
using SampleRepo.Services;
using SampleRepo.Models;
using System.Collections.Generic;
using System.Linq;

public class UserServiceTests
{
    // GetByEmail method tests

    [Fact]
    public void GetByEmail_UserExists_ReturnsUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "test@example.com";
        var expectedUser = new User { Id = userId, Email = email, FullName = "Test User" };

        var mockDbContext = new Mock<AppDbContext>();
        var mockUserDbSet = CreateMockDbSet(new[] { expectedUser });
        mockDbContext.Setup(c => c.Users).Returns(mockUserDbSet.Object);

        var service = new UserService(mockDbContext.Object);

        // Act
        var result = service.GetByEmail(email);

        // Assert
        result.Should().NotBeNull();
        result?.Email.Should().Be(email);
        result?.Id.Should().Be(userId);
    }

    [Fact]
    public void GetByEmail_UserNotFound_ReturnsNull()
    {
        // Arrange
        var email = "nonexistent@example.com";

        var mockDbContext = new Mock<AppDbContext>();
        var mockUserDbSet = CreateMockDbSet(new User[] { });
        mockDbContext.Setup(c => c.Users).Returns(mockUserDbSet.Object);

        var service = new UserService(mockDbContext.Object);

        // Act
        var result = service.GetByEmail(email);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void GetByEmail_MultipleUsersInDatabase_ReturnsCorrectUser()
    {
        // Arrange
        var email = "user2@example.com";
        var userId2 = Guid.NewGuid();
        var users = new[]
        {
            new User { Id = Guid.NewGuid(), Email = "user1@example.com", FullName = "User One" },
            new User { Id = userId2, Email = "user2@example.com", FullName = "User Two" },
            new User { Id = Guid.NewGuid(), Email = "user3@example.com", FullName = "User Three" }
        };
        var expectedUser = users.First(u => u.Email == email);

        var mockDbContext = new Mock<AppDbContext>();
        var mockUserDbSet = CreateMockDbSet(users);
        mockDbContext.Setup(c => c.Users).Returns(mockUserDbSet.Object);

        var service = new UserService(mockDbContext.Object);

        // Act
        var result = service.GetByEmail(email);

        // Assert
        result.Should().NotBeNull();
        result?.Email.Should().Be(email);
        result?.Id.Should().Be(userId2);
    }

    [Fact]
    public void GetByEmail_EmptyEmailString_ReturnsNull()
    {
        // Arrange
        var email = string.Empty;
        var users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                Email = "user1@example.com",
                FullName = "User One"
            }
        };
        var mockDbContext = new Mock<AppDbContext>();
        var mockUserDbSet = CreateMockDbSet(users);
        mockDbContext.Setup(c => c.Users).Returns(mockUserDbSet.Object);

        var service = new UserService(mockDbContext.Object);

        // Act
        var result = service.GetByEmail(email);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void GetByEmail_CaseSensitiveMatch_ReturnsCorrectUser()
    {
        // Arrange
        var email = "Test@Example.com";
        var users = new[]
        {
            new User { Id = Guid.NewGuid(), Email = "test@example.com", FullName = "User One" }
        };

        var mockDbContext = new Mock<AppDbContext>();
        var mockUserDbSet = CreateMockDbSet(users);
        mockDbContext.Setup(c => c.Users).Returns(mockUserDbSet.Object);

        var service = new UserService(mockDbContext.Object);

        // Act
        var result = service.GetByEmail(email);

        // Assert
        result.Should().BeNull();
    }

    // Helper method to create mock DbSet
    private static Mock<DbSet<User>> CreateMockDbSet(IEnumerable<User> sourceList)
    {
        var queryable = sourceList.AsQueryable();
        var mockDbSet = new Mock<DbSet<User>>();

        mockDbSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockDbSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockDbSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockDbSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        return mockDbSet;
    }
}
