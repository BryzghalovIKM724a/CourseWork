using System;
using System.Threading.Tasks;
using CourseWork.Application.Services;
using CourseWork.Core.DTOs;
using CourseWork.Core.Interfaces;
using Moq;
using Xunit;

namespace CourseWork.Tests;

public class DeviceServiceTests
{
    private readonly Mock<IDeviceRepository> _repository = new();
    private readonly DeviceService _service;

    public DeviceServiceTests()
    {
        _service = new DeviceService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsDevices()
    {
        var devices = new[]
        {
            new DeviceDto { Id = 1, Name = "Шумомір №1" },
            new DeviceDto { Id = 2, Name = "Шумомір №2" }
        };

        _repository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(devices);

        var result = await _service.GetAllAsync();

        Assert.Equal(devices, result);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingDevice_ReturnsDevice()
    {
        var device = new DeviceDto
        {
            Id = 1,
            Name = "Шумомір №1"
        };

        _repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(device);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Шумомір №1", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_MissingDevice_ReturnsNull()
    {
        _repository.Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((DeviceDto?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
        _repository.Verify(r => r.GetByIdAsync(99), Times.Once);
    }

    [Fact]
    public async Task AddAsync_ReturnsCreatedDevice()
    {
        var input = new DeviceInputDto
        {
            Name = "Шумомір №3"
        };

        _repository.Setup(r => r.AddAsync(input))
            .ReturnsAsync(new DeviceDto
            {
                Id = 3,
                Name = input.Name
            });

        var result = await _service.AddAsync(input);

        Assert.Equal(3, result.Id);
        Assert.Equal(input.Name, result.Name);

        _repository.Verify(r => r.AddAsync(input), Times.Once);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(99, false)]
    public async Task UpdateAsync_ReturnsExpectedResult(
        int id, bool expected)
    {
        var input = new DeviceInputDto
        {
            Name = "Оновлений шумомір"
        };

        _repository.Setup(r => r.UpdateAsync(id, input))
            .ReturnsAsync(expected);

        var result = await _service.UpdateAsync(id, input);

        Assert.Equal(expected, result);
        _repository.Verify(r => r.UpdateAsync(id, input), Times.Once);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(99, false)]
    public async Task DeleteAsync_ReturnsExpectedResult(
        int id, bool expected)
    {
        _repository.Setup(r => r.DeleteAsync(id))
            .ReturnsAsync(expected);

        var result = await _service.DeleteAsync(id);

        Assert.Equal(expected, result);
        _repository.Verify(r => r.DeleteAsync(id), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DeviceHasMeasurements_ThrowsException()
    {
        _repository.Setup(r => r.DeleteAsync(1))
            .ThrowsAsync(new InvalidOperationException());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteAsync(1));
    }
}