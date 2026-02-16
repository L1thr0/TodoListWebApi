using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ToDoList.Dto;
using ToDoList.Interfaces;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        public AuthController(IUserRepository userRepository, IMapper mapper, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _mapper = mapper;
        }

        [HttpPost("register")]
        public IActionResult RegisterUser([FromBody] RegisterUserDto userRegister)
        {
            if (userRegister == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = _userRepository.GetAllUsers()
                .FirstOrDefault(u => u.Email == userRegister.Email);

            if (user != null)
            {
                ModelState.AddModelError("", "User with the same email already exists");
                return StatusCode(422, ModelState);
            }

            var userMap = _mapper.Map<User>(userRegister);

            var hashedPassword = new PasswordHasher<User>()
                .HashPassword(userMap, userRegister.Password);

            userMap.PasswordHash = hashedPassword;

            if (!_userRepository.CreateUser(userMap))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }

            return StatusCode(201, "Successfuly created");
        }

        [HttpPost("login")]
        public IActionResult LoginUser([FromBody] LoginUserDto userLogin)
        {
            if (userLogin == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = _userRepository.GetAllUsers()
                .FirstOrDefault(u => u.Email == userLogin.Email);

            if (user == null)
            {
                return StatusCode(404, "User not found");
            }

            if(new PasswordHasher<User>().VerifyHashedPassword(user,user.PasswordHash,userLogin.Password)
                == PasswordVerificationResult.Failed)
            {
                return BadRequest("Wrong Password");
            }

            string token = CreateToken(user);
            return Ok(token);
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration.GetValue<string>("AppSettings:Token")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _configuration.GetValue<string>("Appsettings:Issuer"),
                audience: _configuration.GetValue<string>("Appsettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
