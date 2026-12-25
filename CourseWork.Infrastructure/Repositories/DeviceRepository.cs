using AutoMapper;
using CourseWork.Core.DTOs;
using CourseWork.Core.Entities;
using CourseWork.Core.Interfaces;
using CourseWork.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CourseWork.Infrastructure.Repositories
{
    public class DeviceRepository : IDeviceRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public DeviceRepository(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DeviceDto>> GetAllAsync()
        {
            var devices = await _context.Devices
                .OrderBy(d => d.Name)
                .ToListAsync();

            return _mapper.Map<List<DeviceDto>>(devices);
        }

        public async Task<DeviceDto?> GetByIdAsync(int id)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
            {
                return null;
            }

            return _mapper.Map<DeviceDto>(device);
        }

        public async Task<DeviceDto> AddAsync(DeviceInputDto device)
        {
            var newDevice = _mapper.Map<Device>(device);

            _context.Devices.Add(newDevice);
            await _context.SaveChangesAsync();

            return _mapper.Map<DeviceDto>(newDevice);
        }

        public async Task<bool> UpdateAsync(int id, DeviceInputDto device)
        {
            var existingDevice = await _context.Devices.FindAsync(id);

            if (existingDevice == null)
            {
                return false;
            }

            _mapper.Map(device, existingDevice);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
            {
                return false;
            }

            bool hasMeasurements = await _context.NoiseMeasurements
                .AnyAsync(m => m.DeviceId == id);

            if (hasMeasurements)
            {
                throw new InvalidOperationException(
                    "Неможливо видалити пристрій, для якого збережено вимірювання.");
            }

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}