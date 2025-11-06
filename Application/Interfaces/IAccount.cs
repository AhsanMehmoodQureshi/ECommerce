
using Application.DTOs.AppUserDto;
using Application.DTOs.CreateUserDto;
using Application.DTOs.LoginDto;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IAccount
    {
        Task<LoginResDto?> UserLoginAsync(LoginReqDto loginReq);
        Task<AppUser?> CreateAppUser(CreateUserReqDto appUserReq);
        Task<AppUserResDto?> GetAppUser();
        Task<bool?> CheckEmailAlreadyExist(string email);  

    }
}
