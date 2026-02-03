using MCAPI.Application.DTOs;
using MCAPI.Application.IServices;
using MCAPI.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MCAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private IUserService _userService;
        private IUserRoleService _userRoleService;
        private IConfiguration _config;
        private IRefreshTokenService _refreshTokenService;

        public AuthController(IUserService userService, IUserRoleService userRoleService, IRefreshTokenService refreshTokenService, IConfiguration config)
        {
            _userService = userService;
            _userRoleService = userRoleService;
            _refreshTokenService = refreshTokenService;
            _config = config;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromQuery] LoginDTO loginDto)
        {
            var user = await _userService.Get(loginDto);
            if (user == null)
            {
                return NotFound("User not found");
            }
            if(!Password.VerifyPassword(loginDto, user.Password))
            {
                return BadRequest("Incorrect Password");
            }
          
            var userRoles = await _userRoleService.GetUserRolesAsync(loginDto);
            var token = new JWTToken(_config).GenerateToken(user, userRoles);
            var refreshToken = RefreshTokenGenerator.Generate(HttpContext.Connection.RemoteIpAddress?.ToString(), user.Id);

            // save refresh token to DB
            //user.RefreshToken = refreshToken;
            await _refreshTokenService.Add(refreshToken);

            return Ok(new
            {
                accessToken = token,
                refreshToken = refreshToken.Token
            });
            // return Ok(token);


        }




        [HttpPost]
        [Route("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDTO dto)
        {
            var token = await _refreshTokenService.Get(dto.RefreshToken);

            if (token == null || token.IsExpired)
                return Unauthorized("Invalid or expired refresh token");
            var appUser = await _userService.Get(token.UserId);
            var loginDTO = new LoginDTO();
            loginDTO.Email = appUser.Email;
            var userRoles = await _userRoleService.GetUserRolesAsync(loginDTO);

            var newJwtToken = new JWTToken(_config).GenerateToken(appUser, userRoles);
            var newRefreshToken = RefreshTokenGenerator.Generate(HttpContext.Connection.RemoteIpAddress?.ToString(), appUser.Id);

            // rotate refresh token
            token.Token = newRefreshToken.Token;
            token.Created = newRefreshToken.Created;
            token.Expires = newRefreshToken.Expires;
            token.CreatedByIp = newRefreshToken.CreatedByIp;
            token.UserId = newRefreshToken.UserId;
            await _refreshTokenService.Update(token);

            return Ok(new
            {
                accessToken = newJwtToken,
                refreshToken = newRefreshToken.Token
            });
        }




        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))

                if (userId == null)
                return Unauthorized();

            await _refreshTokenService.RevokeByUserId(userId);

            return Ok("Logged out successfully");
        }



    }
}
