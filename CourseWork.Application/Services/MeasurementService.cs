using CourseWork.Core.DTOs;
using CourseWork.Core.Interfaces;

namespace CourseWork.Application.Services
{
    public class MeasurementService
    {
        private readonly IMeasurementRepository _measurementRepository;
        private readonly IDeviceRepository _deviceRepository;
        private readonly NoiseClassifier _classifier;

        public MeasurementService(
            IMeasurementRepository measurementRepository,
            IDeviceRepository deviceRepository,
            NoiseClassifier classifier)
        {
            _measurementRepository = measurementRepository;
            _deviceRepository = deviceRepository;
            _classifier = classifier;
        }

        public Task<IEnumerable<NoiseMeasurementDto>> GetAllAsync(
            int? deviceId = null)
        {
            return _measurementRepository.GetAllAsync(deviceId);
        }

        public async Task<NoiseMeasurementDto> AddAsync(
            NoiseMeasurementInputDto input)
        {
            if (input.LevelDb == null)
            {
                throw new ArgumentException("Введіть рівень шуму");
            }

            double levelDb = input.LevelDb.Value;

            string category = _classifier.GetCategory(levelDb);

            var device = await _deviceRepository.GetByIdAsync(input.DeviceId);

            if (device == null)
            {
                throw new ArgumentException("Пристрій не знайдено");
            }

            var measurement = new NoiseMeasurementDto
            {
                LevelDb = levelDb,
                Category = category,
                MeasuredAt = DateTime.UtcNow,
                DeviceId = device.Id,
                DeviceName = device.Name
            };

            return await _measurementRepository.AddAsync(measurement);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _measurementRepository.DeleteAsync(id);
        }
    }
}