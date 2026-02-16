using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Dto;
using ToDoList.Interfaces;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    [Route("api/projects")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public ProjectController(IProjectRepository projectRepository, IUserRepository userRepository, IMapper mapper)
        {
            _projectRepository = projectRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Project>))]
        [ProducesResponseType(400)]
        public IActionResult GetAllProjects()
        {
            var projects = _projectRepository.GetAllProjects();
            var projectsDto = _mapper.Map<List<ProjectDto>>(projects);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(projectsDto);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(200, Type = typeof(Project))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetProjectById(int id)
        {
            if (!_projectRepository.IsProjectExistsById(id))
                return NotFound("Project not found");

            var project = _projectRepository.GetProjectById(id);
            var projectDto = _mapper.Map<ProjectDto>(project);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(projectDto);
        }

        [HttpGet("title/{title}")]
        [ProducesResponseType(200, Type = typeof(Project))]
        [ProducesResponseType(400)]
        public IActionResult GetProjectByTitle(string title)
        {
            var project = _projectRepository.GetProjectByTitle(title);
            var projectDto = _mapper.Map<ProjectDto>(project);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(projectDto);
        }

        [HttpGet("{id}/title")]
        [ProducesResponseType(200, Type = typeof(string))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetProjectTitleById(int id)
        {
            if (!_projectRepository.IsProjectExistsById(id))
                return NotFound("Project not found");

            var title = _projectRepository.GetProjectTitleById(id);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(title);
        }

        [HttpGet("{id}/description")]
        [ProducesResponseType(200, Type = typeof(string))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetProjectDescriptionById(int id)
        {
            if (!_projectRepository.IsProjectExistsById(id))
                return NotFound("Project not found");

            var description = _projectRepository.GetProjectDescriptionById(id);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(description);
        }

        [HttpGet("{id}/todo-lists")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<TodoList>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetProjectTodoListsById(int id)
        {
            if (!_projectRepository.IsProjectExistsById(id))
                return NotFound("Project not found");

            var todoLists = _projectRepository.GetProjectTodoListsById(id);
            var todoListsDto = _mapper.Map<List<TodoListDto>>(todoLists);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(todoListsDto);
        }

        [HttpGet("{id}/users")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<User>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetUsersByProjectId(int id)
        {
            if (!_projectRepository.IsProjectExistsById(id))
                return NotFound("Project not found");

            var users = _projectRepository.GetUsersByProjectId(id);
            var usersDto = _mapper.Map<List<UserDto>>(users);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(usersDto);
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult CreateProject([FromQuery] int userId, [FromBody] ProjectDto projectCreate)
        {
            if (!_userRepository.IsUserExistsById(userId))
                return NotFound("User not found");

            if (projectCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var projectMap = _mapper.Map<Project>(projectCreate);

            if (!_projectRepository.CreateProject(userId, projectMap))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }

            return StatusCode(201, "Successfuly created");
        }

        [HttpPost("{id}/user")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult AddUserToProject(int id, [FromQuery] int userId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_userRepository.IsUserExistsById(userId))
                return NotFound("User not found");

            var project = _projectRepository.GetProjectById(id);

            if (project == null)
                return NotFound("Project not found");

            if (!_projectRepository.AddProjectToUser(userId, project))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }
            return StatusCode(201, "Successfuly added");
        }

        [HttpPut("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UpdateProject(int id,[FromBody] ProjectDto projectUpdate)
        {
            if (projectUpdate == null)
                return BadRequest(ModelState);

            if (id != projectUpdate.Id)
                return NotFound(ModelState);

            if (!_projectRepository.IsProjectExistsById(id))
                return NotFound("Project not found");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var projectMap = _mapper.Map<Project>(projectUpdate);

            if (!_projectRepository.UpdateProject(projectMap))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult RemoveProject(int id)
        {
            if (!_projectRepository.IsProjectExistsById(id))
                return NotFound("Project not found");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var projectDelete = _projectRepository.GetProjectById(id);

            if (!_projectRepository.RemoveProject(projectDelete))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}   
