using CCMS.BLL.DTOs;
using CCMS.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace CCMS.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        // POST: api/account/register
        [HttpPost("register")]
        public IActionResult Register(UserRegisterDTO userDTO)
        {
            try
            {
                _userService.Register(userDTO);

                return Ok("Registration successful.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        
        [HttpPost("register-staff")]
        [Authorize(Roles = "Admin")]
        public IActionResult RegisterStaff(UserRegisterDTO userDTO, int departmentId)
        {
            try
            {
                _userService.RegisterStaff(userDTO, departmentId);

                return Ok("Staff registration successful.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        
        [HttpPost("register-manager")]
        [Authorize(Roles = "Admin")]
        public IActionResult RegisterManager(UserRegisterDTO userDTO, int departmentId)
        {
            try
            {
                _userService.RegisterManager(userDTO, departmentId);
                return Ok("Department Manager registration successful.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("staff")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetStaffByDepartment([FromQuery] int departmentId)
        {
            try
            {
                var staff = _userService.GetStaffByDepartment(departmentId);
                return Ok(staff);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDTO userDTO)
        {
            UserDTO? user = _userService.Login(userDTO);

            if (user == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            if (user.DepartmentId.HasValue)
            {
                claims.Add(new Claim(
                    "DepartmentId",
                    user.DepartmentId.Value.ToString()
                ));
            }

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.Role);

            return Ok(new
            {
                message = "Login successful.",
                role = user.Role
            });
        }
        
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            HttpContext.Session.Clear();

            return Ok("Logout successful.");
        }
    }
}