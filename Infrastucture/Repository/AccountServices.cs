using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.AppUserDto;
using Application.DTOs.CreateUserDto;
using Application.DTOs.LoginDto;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Helper;
using Infrastucture.Database;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Infrastucture.Repository
{
    public class AccountServices : IAccount
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AccountServices(IMapper mapper, ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _mapper = mapper;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool?> CheckEmailAlreadyExist(string email)
        {
            bool exists = await _context.AppUsers.AnyAsync(u => u.Email == email);
            if (exists)
            {
                return true;
            }
            return false;
        }

        public async Task<AppUser?> CreateAppUser(CreateUserReqDto appUserReq)
        {
            try
            {
                var appUser = _mapper.Map<AppUser>(appUserReq);
                appUser.CreatedAt = DateTime.UtcNow;
                appUser.Password = appUserReq.Password;
                appUser.Password = PasswordHasherHelper.Encrypt(appUser.Password??"");
                await _context.AppUsers.AddAsync(appUser);
                await _context.SaveChangesAsync();
                return appUser;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<AppUserResDto?> GetAppUser()
        {
            var userIdString = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
                return null;

            if (!Guid.TryParse(userIdString, out Guid userId))
                return null;

            var user = await _context.AppUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user == null) return null;

            return _mapper.Map<AppUserResDto>(user);

        }

        public async Task<LoginResDto?> UserLoginAsync(LoginReqDto loginReq)
        {
            var user= await _context.AppUsers.Where(x=>x.Email==loginReq.Email).FirstOrDefaultAsync();
            if (user==null)return null;
            return new LoginResDto
            {
                Password = PasswordHasherHelper.Decrypt(user.Password??"") == loginReq.Password,
                Email=user.Email,
                UserID=user.UserID,
                status=user.Status,
                role=user.Role,
            };
        }

    }
}
