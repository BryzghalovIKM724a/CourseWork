using CourseWork.Core.DTOs;
using CourseWork.Core.Interfaces;

namespace CourseWork.Application.Services
{
    public class DeviceService
    {
        private readonly IDeviceRepository _repository;

        public DeviceService(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<DeviceDto>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public Task<DeviceDto?> GetByIdAsync(int id)
        {
            return _repository.GetByIdAsync(id);
        }

        public Task<DeviceDto> AddAsync(DeviceInputDto device)
        {
            return _repository.AddAsync(device);
        }

        public Task<bool> UpdateAsync(int id, DeviceInputDto device)
        {
            return _repository.UpdateAsync(id, device);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }
    }
}