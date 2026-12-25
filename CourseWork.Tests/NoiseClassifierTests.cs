using System;
using CourseWork.Application.Services;
using Xunit;

namespace CourseWork.Tests;

public class NoiseClassifierTests
{
    private readonly NoiseClassifier _classifier = new NoiseClassifier();

    [Theory]
    [InlineData(0.0, "Тихо")]
    [InlineData(25.0, "Тихо")]
    [InlineData(39.9, "Тихо")]
    [InlineData(40.0, "Помірно")]
    [InlineData(55.0, "Помірно")]
    [InlineData(69.9, "Помірно")]
    [InlineData(70.0, "Голосно")]
    [InlineData(78.0, "Голосно")]
    [InlineData(84.9, "Голосно")]
    [InlineData(85.0, "Шкідливо")]
    [InlineData(100.0, "Шкідливо")]
    [InlineData(140.0, "Шкідливо")]
    public void GetCategory_ValidLevel_ReturnsExpectedCategory(
        double levelDb, string expected)
    {
        string actual = _classifier.GetCategory(levelDb);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(140.1)]
    [InlineData(double.NaN)]
    public void GetCategory_InvalidLevel_ThrowsArgumentException(
        double levelDb)
    {
        Assert.Throws<ArgumentException>(
            () => _classifier.GetCategory(levelDb));
    }
}