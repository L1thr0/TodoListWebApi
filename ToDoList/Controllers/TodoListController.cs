using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Dto;
using ToDoList.Interfaces;
using ToDoList.Models;


namespace ToDoList.Controllers
{
    [Route("api/todo-lists")]
    [ApiController]
    public class TodoListController : ControllerBase
    {
        private readonly ITodoListRepository _todolistRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IMapper _mapper;
        public TodoListController(ITodoListRepository todolistRepository, IProjectRepository projectRepository, IMapper mapper)
        {
            _todolistRepository = todolistRepository;
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<TodoList>))]
        [ProducesResponseType(400)]
        public IActionResult GetAllTodoLists()
        {
            var todoLists = _todolistRepository.GetAllTodoLists();
            var todoListsDto = _mapper.Map<List<TodoListDto>>(todoLists);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(todoListsDto);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(200, Type = typeof(TodoList))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetTodoListById(int id)
        {
            if (!_todolistRepository.IsTodoListExistsById(id))
                return NotFound("TodoList not found");

            var todoList = _todolistRepository.GetTodoListById(id);
            var todoListDto = _mapper.Map<TodoListDto>(todoList);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(todoListDto);
        }

        [HttpGet("title/{title}")]
        [ProducesResponseType(200, Type = typeof(TodoList))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetTodoListByTitle(string title)
        {
            var todoList = _todolistRepository.GetTodoListByTitle(title);
            var todoListDto = _mapper.Map<TodoListDto>(todoList);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(todoListDto);
        }


        [HttpGet("{id}/title")]
        [ProducesResponseType(200, Type = typeof(string))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetTodoListTitleById(int id)
        {
            if (!_todolistRepository.IsTodoListExistsById(id))
                return NotFound("TodoList not found");

            var title = _todolistRepository.GetTodoListTitleById(id);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(title);
        }

        [HttpGet("{id}/description")]
        [ProducesResponseType(200, Type = typeof(string))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetTodoListDescriptionById(int id)
        {
            if (!_todolistRepository.IsTodoListExistsById(id))
                return NotFound("TodoList not found");

            var description = _todolistRepository.GetTodoListDescriptionById(id);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(description);
        }


        [HttpGet("{id}/todo-items")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<TodoItem>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetTodoItemsByTodoListId(int id)
        {
            if (!_todolistRepository.IsTodoListExistsById(id))
                return NotFound("TodoList not found");

            var todoItems = _todolistRepository.GetTodoItemsByTodoListId(id);
            var todoItemsDto = _mapper.Map<List<TodoItemDto>>(todoItems);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(todoItemsDto);
        }

        [HttpGet("{id}/project")]
        [ProducesResponseType(200, Type = typeof(ProjectDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetProjectByTodoListId(int id)
        {
            if (!_todolistRepository.IsTodoListExistsById(id))
                return NotFound("TodoList not found");

            var project = _todolistRepository.GetProjectByTodoListId(id);
            var projectDto = _mapper.Map<ProjectDto>(project);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(projectDto);
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult CreateTodoList([FromQuery] int projectId, [FromBody] TodoListDto todoListCreate)
        {
            if (!_projectRepository.IsProjectExistsById(projectId))
                return NotFound("Project not found");

            if (todoListCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var todoListMap = _mapper.Map<TodoList>(todoListCreate);
            todoListMap.Project = _projectRepository.GetProjectById(projectId);

            if (!_todolistRepository.CreateTodoList(todoListMap))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }

            return StatusCode(201, "Successfuly created");
        }

        [HttpPut("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult UpdateTodoList(int id, [FromQuery] int projectId, [FromBody] TodoListDto todoListUpdate)
        {
            if (todoListUpdate == null)
                return BadRequest(ModelState);

            if (id != todoListUpdate.Id)
                return NotFound(ModelState);

            if (!_projectRepository.IsProjectExistsById(projectId))
                return NotFound("Project not found");

            if (!_todolistRepository.IsTodoListExistsById(id))
                return NotFound("TodoList not found");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var todoListMap = _mapper.Map<TodoList>(todoListUpdate);

            todoListMap.Project = _projectRepository.GetProjectById(projectId);

            if (!_todolistRepository.UpdateTodoList(todoListMap))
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
        public IActionResult RemoveProject(int id)
        {
            if (!_todolistRepository.IsTodoListExistsById(id))
                return NotFound("TodoList not found");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var todoListDelete = _todolistRepository.GetTodoListById(id);

            if (!_todolistRepository.RemoveTodoList(todoListDelete))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
