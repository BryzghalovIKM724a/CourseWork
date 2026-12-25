using System;
using System.Threading.Tasks;
using CourseWork.Application.Services;
using CourseWork.Core.DTOs;
using CourseWork.Core.Interfaces;
using Moq;
using Xunit;

namespace CourseWork.Tests;

public class MeasurementServiceTests
{
    private readonly Mock<IMeasurementRepository> _measurements = new();
    private readonly Mock<IDeviceRepository> _devices = new();
    private readonly MeasurementService _service;

    public MeasurementServiceTests()
    {
        _devices.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new DeviceDto
            {
                Id = 1,
                Name = "Шумомір №1"
            });

        _measurements.Setup(r => r.AddAsync(
            It.IsAny<NoiseMeasurementDto>()))
            .Returns((NoiseMeasurementDto m) => Task.FromResult(m));

        _service = new MeasurementService(
            _measurements.Object,
            _devices.Object,
            new NoiseClassifier());
    }

    [Fact]
    public async Task AddAsync_ValidData_SavesMeasurement()
    {
        var input = new NoiseMeasurementInputDto
        {
            DeviceId = 1,
            LevelDb = 75
        };

        var result = await _service.AddAsync(input);

        Assert.Equal(1, result.DeviceId);
        Assert.Equal("Шумомір №1", result.DeviceName);
        Assert.Equal(75.0, result.LevelDb);
        Assert.Equal("Голосно", result.Category);

        _measurements.Verify(r => r.AddAsync(
            It.IsAny<NoiseMeasurementDto>()), Times.Once);
    }

    [Theory]
    [InlineData(1, null)]
    [InlineData(1, -1.0)]
    [InlineData(1, 141.0)]
    [InlineData(2, 75.0)]
    public async Task AddAsync_InvalidData_ThrowsException(
        int deviceId, double? levelDb)
    {
        var input = new NoiseMeasurementInputDto
        {
            DeviceId = deviceId,
            LevelDb = levelDb
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddAsync(input));

        _measurements.Verify(r => r.AddAsync(
            It.IsAny<NoiseMeasurementDto>()), Times.Never);
    }
}