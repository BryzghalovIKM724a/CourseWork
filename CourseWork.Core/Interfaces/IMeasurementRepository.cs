using CourseWork.Core.DTOs;

namespace CourseWork.Core.Interfaces
{
    public interface IMeasurementRepository
    {
        Task<IEnumerable<NoiseMeasurementDto>> GetAllAsync(int? deviceId = null);

        Task<NoiseMeasurementDto> AddAsync(NoiseMeasurementDto measurement);

        Task<bool> DeleteAsync(int id);
    }
}