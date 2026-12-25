using CourseWork.Core.DTOs;

namespace CourseWork.Core.Interfaces
{
    public interface IDeviceRepository
    {
        Task<IEnumerable<DeviceDto>> GetAllAsync();

        Task<DeviceDto?> GetByIdAsync(int id);

        Task<DeviceDto> AddAsync(DeviceInputDto device);

        Task<bool> UpdateAsync(int id, DeviceInputDto device);

        Task<bool> DeleteAsync(int id);
    }
}