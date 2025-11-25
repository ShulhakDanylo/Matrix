using AutoMapper;
using Matrix.BLL.DTOs.Users;
using Matrix.BLL.DTOs.Users.Register;
using Matrix.DAL.Entities;namespace Matrix.BLL.Mappers;

public class UsersProfile : Profile
{
    public UsersProfile()
    {
        CreateMap<UserRegisterRequestDto, User>();
        CreateMap<User, UserResponseDto>();
    }
}