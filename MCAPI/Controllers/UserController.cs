using FluentValidation;
using MCAPI.Application.DTOs;
using MCAPI.Application.IServices;
using MCAPI.Core.Models;
using MCAPI.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;

namespace MCAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IValidator<UserDTO> _personValidator;
        //public IActionResult Index()
        //{
        //    return View();
        //}

        public UserController(IUserService userService, IValidator<UserDTO> personValidator)
        {
            _personValidator = personValidator;
            _userService = userService;

        }


        //[Authorize]
        //[HttpGet("claims")]
        //public IActionResult GetUserClaims()
        //{
        //    var user = User;

        //    var email = user.FindFirst(ClaimTypes.Email)?.Value;
        //    var role = user.FindFirst(ClaimTypes.Role)?.Value;

        //    return Ok(new
        //    {
        //        Role = role,
        //        Email = email
        //    });
        //}

        [Authorize]
        [HttpGet("claims")]
        public IActionResult GetUserClaims()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            var roles = User
                .FindAll(ClaimTypes.Role)
                .Select(r => r.Value)
                .ToList();

            return Ok(new
            {
                Email = email,
                Roles = roles
            });
        }




        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register(UserDTO userDTO)
        {
            //if (!Helper.Email.IsValid(userDTO.Email))
            //{
            //    return BadRequest();
            //}

            var validate = _personValidator.Validate(userDTO);
            if (!validate.IsValid)
            {
                return BadRequest(validate.Errors);
            }
            userDTO.Password = Helper.Password.HashPassword(userDTO);
            var result = await _userService.Add(userDTO);

            if (result == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            return Ok(StatusCodes.Status201Created);
            //end of register method
        }



    }
}
