using Application.DTOs.AppUserDto;
using Application.DTOs.LoginDto;
using Application.Interfaces;
using Domain.Enums;
using ECommerce.Utils;
using Infrastructure.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AccountController : ControllerBase
    {
        private readonly IAccount _appUser;
        private readonly IConfiguration _configuration;
        public AccountController(IAccount appUser, IConfiguration configuration)
        {
            _appUser = appUser;
            _configuration = configuration;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserReqDto appUserReqDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else if (appUserReqDto != null)
            {
                if (!EmailValidator.IsValidEmail(appUserReqDto.Email ?? ""))
                {
                    return BadRequest("Email format is not valid.");
                }
                if (!PhoneNumberValidator.IsValidPhoneNumber(appUserReqDto.PhoneNumber ?? ""))
                {
                    return BadRequest("Phone number is invalid.");
                }
                if (!PasswordValidator.IsValid(appUserReqDto.Password??"", out var error))
                {
                    return BadRequest(new { message = error });
                }
                var emailExist = await _appUser.CheckEmailAlreadyExist(appUserReqDto.Email ?? "");
                if (emailExist == true)
                {
                    return BadRequest("Email already register please try another email");
                }
                else
                {
                    var result = await _appUser.CreateAppUser(appUserReqDto);
                    if (result != null)
                    {
                        return Created("User Successfully Created", new { result.FirstName, result.LastName, result.Email });
                    }
                    else
                    {
                        return BadRequest("User creation failed. Please check input data or try again later.");
                    }
                }

            }
            else
            {
                return BadRequest("Oop Some thing went wrong.");
            }
        }
        [HttpPost("Login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginReqDto loginReqDto)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            var emailExist = await _appUser.CheckEmailAlreadyExist(loginReqDto.Email ?? "");
            if (emailExist == false)
            {
                return NotFound("Invalid email address.");
            }

            var result = await _appUser.UserLoginAsync(loginReqDto);
            if (result != null)
            {
                if (result.Password == true)
                {
                    if (result.status == UserStatusEnum.Active)
                    {
                        JwtTokenService jwt = new JwtTokenService(_configuration);
                        string token = jwt.GenerateToken(result);
                        return Ok(new { email = loginReqDto.Email, token = token });
                    }
                    else if (result.status == UserStatusEnum.Block)
                    {
                        return BadRequest("Your Account has been blocked.please contact customer support team.");
                    }
                    else if (result.status == UserStatusEnum.Banned)
                    {
                        return BadRequest("Your Account has been Banned.please contact customer support team.");
                    }
                    else
                    {
                        return BadRequest("Your cannot login.please contact customer support team.");
                    }
                }
                else
                {
                    return BadRequest("Please provide valid password.");
                }
            }
            else if (result == null) {
                return Unauthorized("Invalid email address or password incorrect.");
            }
            else
            {
                return Ok(result);
            }
          
        }
    }
}
