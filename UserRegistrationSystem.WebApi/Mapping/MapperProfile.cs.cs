using AutoMapper;
using UserRegistrationSystem.WebApi.DTOs;
using UserRegistrationSystem.WebApi.Models;

namespace Project.Mapping;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<CreateUserDto, User>();

        CreateMap<AddressDto, Address>();

        CreateMap<HouseDto, House>();

        CreateMap<CarDto, Car>();

        CreateMap<FamilyMemberDto, FamilyMember>();
    }
}