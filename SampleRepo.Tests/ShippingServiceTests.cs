namespace SampleRepo.Tests;

using Xunit;
using FluentAssertions;
using SampleRepo.Services;

public class ShippingServiceTests
{
    // CalculateFee method tests

    [Fact]
    public void CalculateFee_NormalWeight_CalculatesFeeCorrectly()
    {
        // Arrange
        var service = new ShippingService();
        var weight = 10m;
        var expected = 100000m;

        // Act
        var result = service.CalculateFee(weight);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void CalculateFee_ZeroWeight_ReturnsZero()
    {
        // Arrange
        var service = new ShippingService();
        var weight = 0m;

        // Act
        var result = service.CalculateFee(weight);

        // Assert
        result.Should().Be(0m);
    }

    [Fact]
    public void CalculateFee_AtMaximumAllowedWeight_CalculatesFeeCorrectly()
    {
        // Arrange
        var service = new ShippingService();
        var weight = 30m;
        var expected = 300000m;

        // Act
        var result = service.CalculateFee(weight);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void CalculateFee_ExceedsMaximumWeight_ReturnsNegativeOne()
    {
        // Arrange
        var service = new ShippingService();
        var weight = 31m;

        // Act
        var result = service.CalculateFee(weight);

        // Assert
        result.Should().Be(-1m);
    }

    [Fact]
    public void CalculateFee_FarExceedsMaximumWeight_ReturnsNegativeOne()
    {
        // Arrange
        var service = new ShippingService();
        var weight = 100m;

        // Act
        var result = service.CalculateFee(weight);

        // Assert
        result.Should().Be(-1m);
    }

    [Fact]
    public void CalculateFee_SmallDecimalWeight_CalculatesFeeCorrectly()
    {
        // Arrange
        var service = new ShippingService();
        var weight = 0.5m;
        var expected = 5000m;

        // Act
        var result = service.CalculateFee(weight);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void CalculateFee_NegativeWeight_StillCalculatesFee()
    {
        // Arrange
        var service = new ShippingService();
        var weight = -5m;
        var expected = -50000m;

        // Act
        var result = service.CalculateFee(weight);

        // Assert
        result.Should().Be(expected);
    }
}
