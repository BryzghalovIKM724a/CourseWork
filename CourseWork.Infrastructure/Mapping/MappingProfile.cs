using AutoMapper;
using CourseWork.Core.DTOs;
using CourseWork.Core.Entities;

namespace CourseWork.Infrastructure.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Device, DeviceDto>();

            CreateMap<DeviceInputDto, Device>()
                .ForMember(d => d.Id, opt => opt.Ignore());

            CreateMap<NoiseMeasurement, NoiseMeasurementDto>();

            CreateMap<NoiseMeasurementDto, NoiseMeasurement>()
                .ForMember(m => m.Id, opt => opt.Ignore())
                .ForMember(m => m.Device, opt => opt.Ignore());
        }
    }
}