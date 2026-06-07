namespace SampleRepo.Tests;

using Xunit;
using FluentAssertions;
using SampleRepo.Services;

public class CounterServiceTests
{
    // Increment method tests
    
    [Fact]
    public void Increment_SingleCall_IncrementsByOne()
    {
        // Arrange
        var service = new CounterService();
        var initialCount = service.Count;

        // Act
        service.Increment();

        // Assert
        service.Count.Should().Be(initialCount + 1);
    }

    [Fact]
    public void Increment_MultipleCallsInSequence_IncrementsCorrectly()
    {
        // Arrange
        var service = new CounterService();

        // Act
        service.Increment();
        service.Increment();
        service.Increment();

        // Assert
        service.Count.Should().Be(3);
    }

    [Fact]
    public void Increment_FromNonZeroValue_IncrementsFromCurrentValue()
    {
        // Arrange
        var service = new CounterService();
        service.Increment();
        service.Increment();

        // Act
        service.Increment();

        // Assert
        service.Count.Should().Be(3);
    }

    [Fact]
    public void Increment_LargeNumberOfCalls_ReachesExpectedValue()
    {
        // Arrange
        var service = new CounterService();
        var iterations = 1000;

        // Act
        for (int i = 0; i < iterations; i++)
        {
            service.Increment();
        }

        // Assert
        service.Count.Should().Be(iterations);
    }

    // Reset method tests

    [Fact]
    public void Reset_AfterIncrements_ResetsToZero()
    {
        // Arrange
        var service = new CounterService();
        service.Increment();
        service.Increment();
        service.Increment();

        // Act
        service.Reset();

        // Assert
        service.Count.Should().Be(0);
    }

    [Fact]
    public void Reset_WhenCountIsZero_StaysAtZero()
    {
        // Arrange
        var service = new CounterService();

        // Act
        service.Reset();

        // Assert
        service.Count.Should().Be(0);
    }

    [Fact]
    public void Reset_MultipleTimesInSequence_RemainAtZero()
    {
        // Arrange
        var service = new CounterService();
        service.Increment();

        // Act
        service.Reset();
        service.Reset();
        service.Reset();

        // Assert
        service.Count.Should().Be(0);
    }

    [Fact]
    public void Reset_ThenIncrementAgain_AllowsReuse()
    {
        // Arrange
        var service = new CounterService();
        service.Increment();
        service.Increment();
        service.Reset();

        // Act
        service.Increment();

        // Assert
        service.Count.Should().Be(1);
    }
}
