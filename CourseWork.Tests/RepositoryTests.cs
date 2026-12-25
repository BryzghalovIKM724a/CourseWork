using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CourseWork.Application.Services;
using CourseWork.Core.DTOs;
using CourseWork.Infrastructure.Data;
using CourseWork.Infrastructure.Mapping;
using CourseWork.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CourseWork.Tests;

public class RepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _db;
    private readonly DeviceRepository _devices;
    private readonly MeasurementRepository _measurements;

    public RepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        _db = new ApplicationDbContext(options);
        _db.Database.OpenConnection();
        _db.Database.EnsureCreated();

        var config = new MapperConfiguration(
            cfg => cfg.AddProfile<MappingProfile>(),
            NullLoggerFactory.Instance);

        var mapper = config.CreateMapper();

        _devices = new DeviceRepository(_db, mapper);
        _measurements = new MeasurementRepository(_db, mapper);
    }

    private Task<DeviceDto> AddDevice(string name)
    {
        return _devices.AddAsync(new DeviceInputDto
        {
            Name = name
        });
    }

    private Task<NoiseMeasurementDto> AddMeasurement(
        int deviceId, int minute)
    {
        return _measurements.AddAsync(new NoiseMeasurementDto
        {
            DeviceId = deviceId,
            LevelDb = 75,
            Category = "Голосно",
            MeasuredAt = new DateTime(
                2026, 1, 1, 12, minute, 0, DateTimeKind.Utc)
        });
    }

    [Fact]
    public async Task GetAllDevices_SortsByName()
    {
        await AddDevice("Шумомір 2");
        await AddDevice("Шумомір 1");

        var devices = await _devices.GetAllAsync();

        Assert.Equal(new[] { "Шумомір 1", "Шумомір 2" },
            devices.Select(d => d.Name));
    }

    [Fact]
    public async Task UpdateDevice_SavesNewName()
    {
        var device = await AddDevice("Шумомір 1");

        var input = new DeviceInputDto
        {
            Name = "Шумомір 2"
        };

        Assert.True(await _devices.UpdateAsync(device.Id, input));

        _db.ChangeTracker.Clear();

        var saved = await _devices.GetByIdAsync(device.Id);

        Assert.Equal(input.Name, saved?.Name);
    }

    [Fact]
    public async Task MissingDevice_CannotBeUpdatedOrDeleted()
    {
        var input = new DeviceInputDto
        {
            Name = "Шумомір 1"
        };

        Assert.Null(await _devices.GetByIdAsync(99));
        Assert.False(await _devices.UpdateAsync(99, input));
        Assert.False(await _devices.DeleteAsync(99));
    }

    [Fact]
    public async Task History_FiltersByDeviceAndShowsNewestFirst()
    {
        var first = await AddDevice("Шумомір 1");
        var second = await AddDevice("Шумомір 2");

        var older = await AddMeasurement(first.Id, 10);
        await AddMeasurement(second.Id, 15);
        var newer = await AddMeasurement(first.Id, 20);

        var history = await _measurements.GetAllAsync(first.Id);

        Assert.Equal(new[] { newer.Id, older.Id },
            history.Select(m => m.Id));

        Assert.All(history,
            m => Assert.Equal(first.Name, m.DeviceName));
    }

    [Fact]
    public async Task DeleteDevice_WithMeasurements_PreservesHistory()
    {
        var device = await AddDevice("Шумомір 1");

        await AddMeasurement(device.Id, 10);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _devices.DeleteAsync(device.Id));

        Assert.NotNull(await _devices.GetByIdAsync(device.Id));
        Assert.Single(await _measurements.GetAllAsync(device.Id));
    }

    [Fact]
    public async Task Device_CanBeDeletedAfterRemovingMeasurement()
    {
        var service = new MeasurementService(
            _measurements, _devices, new NoiseClassifier());

        var device = await AddDevice("Шумомір 1");

        await service.AddAsync(new NoiseMeasurementInputDto
        {
            DeviceId = device.Id,
            LevelDb = 75
        });

        var item = Assert.Single(
            await service.GetAllAsync(device.Id));

        Assert.Equal("Голосно", item.Category);

        Assert.True(await service.DeleteAsync(item.Id));
        Assert.False(await service.DeleteAsync(item.Id));
        Assert.Empty(await service.GetAllAsync(null));

        Assert.True(await _devices.DeleteAsync(device.Id));
        Assert.Null(await _devices.GetByIdAsync(device.Id));
    }

    public void Dispose() => _db.Dispose();
}