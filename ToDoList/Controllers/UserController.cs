using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToDoList.Dto;
using ToDoList.Interfaces;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly  IMapper _mapper;

        public UserController(IUserRepository userRepository, IProjectRepository projectRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<User>))]
        [ProducesResponseType(400)]
        public IActionResult GetAllUsers()
        {
            var users = _userRepository.GetAllUsers();
            var usersDto = _mapper.Map<List<UserDto>>(users);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(usersDto);
        }

        [Authorize]
        [HttpGet("{id}")]
        [ProducesResponseType(200, Type = typeof(User))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetUserById(int id)
        {
            if (!_userRepository.IsUserExistsById(id))
                return NotFound("User not found");

            var user = _userRepository.GetUserById(id);
            var userDto = _mapper.Map<UserDto>(user);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(userDto);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("name/{name}")]
        [ProducesResponseType(200, Type = typeof(User))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetUserByName(string name)
        {
            var user = _userRepository.GetUserByName(name);
            var userDto = _mapper.Map<UserDto>(user);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(userDto);
        }

        [Authorize]
        [HttpGet("{id}/name")]
        [ProducesResponseType(200, Type = typeof(String))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public IActionResult GetUserNameById(int id)
        {
            try
            {
                if (!_userRepository.IsUserExistsById(id))
                    return NotFound("User not found");

                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                if (currentUserIdClaim == null)
                    return Unauthorized("Invalid token: user ID not found");

                var isAdmin = User.IsInRole("Admin");

                var currentUserId = int.Parse(currentUserIdClaim.Value);

                if (!isAdmin && currentUserId != id)
                {
                    return BadRequest("You don't have permission to access this data");
                }


                var name = _userRepository.GetUserNameById(id);

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                return Ok(name);
            }catch(Exception ex)
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }
            
        }

        [Authorize]
        [HttpGet("{id}/email")]
        [ProducesResponseType(200, Type = typeof(String))]
        [ProducesResponseType(400)]
        public IActionResult GetUserEmailById(int id)
        {
            var email = _userRepository.GetUserEmailById(id);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(email);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}/projects")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<User>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetProjectsByUserId(int id)
        {
            if (!_userRepository.IsUserExistsById(id))
                return NotFound("User not found");

            var projects = _userRepository.GetProjectsByUserId(id);
            var projectsDto = _mapper.Map<List<ProjectDto>>(projects);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(projectsDto);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(422)]
        [ProducesResponseType(500)]
        public IActionResult CreateUser([FromQuery] int projectId,[FromBody] CreateUserDto userCreate)
        {
            if (userCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = _userRepository.GetAllUsers()
                .FirstOrDefault(u => u.Email == userCreate.Email);

            if (user != null)
            {
                ModelState.AddModelError("", "User with the same email already exists");
                return StatusCode(422, ModelState);
            }

            var userMap = _mapper.Map<User>(userCreate);
            var hashedPassword = new PasswordHasher<User>()
                .HashPassword(userMap, userCreate.Password);

            userMap.PasswordHash = hashedPassword;

            if (projectId != 0)
            {
                if (!_projectRepository.IsProjectExistsById(projectId))
                    return NotFound("Project not found");

                if (!_userRepository.CreateUser(projectId, userMap))
                {
                    ModelState.AddModelError("", "Something went wrong");
                    return StatusCode(500, ModelState);
                }

                return StatusCode(201, "Successfuly created");
            }
            else
            {
                if (!_userRepository.CreateUser(userMap))
                {
                    ModelState.AddModelError("", "Something went wrong");
                    return StatusCode(500, ModelState);
                }

                return StatusCode(201, "Successfuly created");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/project")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult AddUserToProject(int id, [FromQuery] int projectId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_projectRepository.IsProjectExistsById(projectId))
                return NotFound("Project not found");

            var user = _userRepository.GetUserById(id);

            if (user == null)
                return NotFound("User not found");

            if (!_userRepository.AddUserToProject(projectId, user))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }
            return StatusCode(201, "Successfuly added");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult UpdateUser(int id, [FromBody] UserDto userUpdate)
        {
            if (userUpdate == null)
                return BadRequest(ModelState);

            if (id != userUpdate.Id)
                return NotFound(ModelState);

            if (!_userRepository.IsUserExistsById(id))
                return NotFound("User not found");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userMap = _mapper.Map<User>(userUpdate);

            if (!_userRepository.UpdateUser(userMap))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult RemoveProject(int id)
        {
            if (!_userRepository.IsUserExistsById(id))
                return NotFound("User not found");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userDelete = _userRepository.GetUserById(id);

            if (!_userRepository.RemoveUser(userDelete))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
