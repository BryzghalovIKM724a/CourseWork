using AutoMapper;
using CourseWork.Core.DTOs;
using CourseWork.Core.Entities;
using CourseWork.Core.Interfaces;
using CourseWork.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CourseWork.Infrastructure.Repositories
{
    public class MeasurementRepository : IMeasurementRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public MeasurementRepository(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<NoiseMeasurementDto>> GetAllAsync(
            int? deviceId = null)
        {
            var query = _context.NoiseMeasurements.AsNoTracking();

            if (deviceId != null)
            {
                query = query.Where(m => m.DeviceId == deviceId.Value);
            }

            var measurements = await query
                .Include(m => m.Device)
                .OrderByDescending(m => m.MeasuredAt)
                .ToListAsync();

            return _mapper.Map<List<NoiseMeasurementDto>>(measurements);
        }

        public async Task<NoiseMeasurementDto> AddAsync(
            NoiseMeasurementDto measurement)
        {
            var newMeasurement = _mapper.Map<NoiseMeasurement>(measurement);

            _context.NoiseMeasurements.Add(newMeasurement);
            await _context.SaveChangesAsync();

            await _context.Entry(newMeasurement)
                .Reference(m => m.Device)
                .LoadAsync();

            return _mapper.Map<NoiseMeasurementDto>(newMeasurement);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var measurement = await _context.NoiseMeasurements.FindAsync(id);

            if (measurement == null)
            {
                return false;
            }

            _context.NoiseMeasurements.Remove(measurement);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}