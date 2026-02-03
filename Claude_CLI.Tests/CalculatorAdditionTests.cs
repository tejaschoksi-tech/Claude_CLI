namespace Claude_CLI.Tests;

/// <summary>
/// Test-Driven Development tests for Calculator.Add() method.
/// These tests are written BEFORE implementation (Red phase of TDD).
/// </summary>
public class CalculatorAdditionTests
{
    private readonly Calculator _calculator;

    public CalculatorAdditionTests()
    {
        _calculator = new Calculator();
    }

    #region Basic Functionality Tests

    [Fact]
    public void Add_TwoPositiveIntegers_ReturnsSum()
    {
        // Arrange
        double a = 5;
        double b = 3;
        double expected = 8;

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Add_TwoPositiveDecimals_ReturnsSum()
    {
        // Arrange
        double a = 2.5;
        double b = 3.7;
        double expected = 6.2;

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, actual, precision: 10); // Allow for floating-point precision
    }

    #endregion

    #region Negative Number Tests

    [Fact]
    public void Add_TwoNegativeNumbers_ReturnsNegativeSum()
    {
        // Arrange
        double a = -5;
        double b = -3;
        double expected = -8;

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Add_PositiveAndNegative_ReturnsDifference()
    {
        // Arrange
        double a = 10;
        double b = -3;
        double expected = 7;

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Add_NegativeAndPositive_ReturnsDifference()
    {
        // Arrange
        double a = -5;
        double b = 8;
        double expected = 3;

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, actual);
    }

    #endregion

    #region Zero and Identity Property Tests

    [Theory]
    [InlineData(0, 5, 5)]
    [InlineData(7, 0, 7)]
    [InlineData(0, 0, 0)]
    [InlineData(-3, 0, -3)]
    [InlineData(0, -8, -8)]
    public void Add_WithZero_ReturnsCorrectResult(double a, double b, double expected)
    {
        // Arrange is done via InlineData

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, actual);
    }

    #endregion

    #region Commutative Property Tests

    [Theory]
    [InlineData(5, 3)]
    [InlineData(10.5, -2.3)]
    [InlineData(-7, -4)]
    [InlineData(0, 42)]
    public void Add_CommutativeProperty_BothOrdersReturnSameResult(double a, double b)
    {
        // Arrange - test a+b and b+a

        // Act
        double resultAB = _calculator.Add(a, b);
        double resultBA = _calculator.Add(b, a);

        // Assert
        Assert.Equal(resultAB, resultBA);
    }

    #endregion

    #region Boundary and Precision Tests

    [Fact]
    public void Add_LargeNumbers_ReturnsCorrectSum()
    {
        // Arrange
        double a = 1_000_000;
        double b = 2_000_000;
        double expected = 3_000_000;

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Add_VeryLargeNumbers_ReturnsCorrectSum()
    {
        // Arrange
        double a = 1e15; // 1 quadrillion
        double b = 2e15;
        double expected = 3e15;

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Add_VerySmallDecimals_ReturnsCorrectSum()
    {
        // Arrange
        double a = 0.1;
        double b = 0.2;
        double expected = 0.3;

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        // Use precision parameter due to floating-point representation issues
        Assert.Equal(expected, actual, precision: 10);
    }

    [Fact]
    public void Add_MixedScaleNumbers_ReturnsCorrectSum()
    {
        // Arrange - test adding very large and very small numbers
        double a = 1000000.0;
        double b = 0.0001;
        double expected = 1000000.0001;

        // Act
        double actual = _calculator.Add(a, b);

        // Assert
        Assert.Equal(expected, actual, precision: 10);
    }

    #endregion
}
