using FluentValidation;
using MCAPI.Application.DTOs;
using MCAPI.Application.IServices;
using MCAPI.Core.Models;
using MCAPI.Helper;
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


        [HttpGet("claims")]
        public IActionResult GetUserClaims()
        {
            // Access the ClaimsPrincipal object
            var user = User;

            // Retrieve specific claims
            //var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userId = User.GetUserId();
            //var userId = user.FindFirstValue(ClaimTypes.NameIdentifier)?.Value; // User ID
            //var username = user.FindFirstValue(ClaimTypes.Name); // Username
            var email = user.FindFirst(ClaimTypes.Email)?.Value; // Email
            var role = user.FindFirst(ClaimTypes.Role); // Role

            return Ok(new
            {
                UserId = userId,
                Role = role,
                Email = email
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
