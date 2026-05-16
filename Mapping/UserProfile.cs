using AutoMapper;
using EnterpriseApi.Models;
using EnterpriseApi.DTOs;

namespace EnterpriseApi.Mapping;

public class UserProfile : Profile
{
    public UserProfile()
    {
        // DTO → Entity
        CreateMap<CreateUserDto, User>();

        CreateMap<UpdateUserDto, User>();

        // Entity → DTO
        CreateMap<User, UserResponseDto>();
    }
}