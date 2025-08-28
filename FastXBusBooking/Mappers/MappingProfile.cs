using AutoMapper;
using FastXBusBooking.Models;
using FastXBusBooking.Models.DTOs;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FastXBusBooking.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<BusRequestDto, Bus>();

            CreateMap<Bus, BusResponseDto>()
                .ForMember(dest => dest.BusTypeName, opt => opt.MapFrom(src => src.BusType.TypeName))
                .ForMember(dest => dest.OperatorName, opt => opt.MapFrom(src => src.Operator.OperatorName));

        }
    }
}
