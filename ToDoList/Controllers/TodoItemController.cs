using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Dto;
using ToDoList.Interfaces;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    [Route("api/todo-items")]
    [ApiController]
    public class TodoItemController : ControllerBase
    {
        private readonly ITodoItemRepository _todoItemRepository;
        private readonly ITodoListRepository _todoListrepository;
        private readonly IMapper _mapper;
        public TodoItemController(ITodoItemRepository todoItemrepository, ITodoListRepository todoListrepository, IMapper mapper)
        {
            _todoItemRepository = todoItemrepository;
            _todoListrepository = todoListrepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<TodoItem>))]
        [ProducesResponseType(400)]
        public IActionResult GetAllTodoLists()
        {
            var todoItems = _todoItemRepository.GetAllTodoItems();
            var todoItemsDto = _mapper.Map<List<TodoItemDto>>(todoItems);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(todoItemsDto);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(200, Type = typeof(TodoList))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetTodoItemById(int id)
        {
            if (!_todoItemRepository.IsTodoItemExistsById(id))
                return NotFound("TodoItem not found");

            var todoItem = _todoItemRepository.GetTodoItemById(id);
            var todoItemDto = _mapper.Map<TodoItemDto>(todoItem);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(todoItemDto);
        }

        [HttpGet("title/{title}")]
        [ProducesResponseType(200, Type = typeof(TodoList))]
        [ProducesResponseType(400)]
        public IActionResult GetTodoItemByTitle(string title)
        {
            var todoItem = _todoItemRepository.GetTodoItemByTitle(title);
            var todoItemDto = _mapper.Map<TodoItemDto>(todoItem);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(todoItemDto);
        }

        [HttpGet("{id}/title")]
        [ProducesResponseType(200, Type = typeof(string))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetTodoItemTitleById(int id)
        {
            if (!_todoItemRepository.IsTodoItemExistsById(id))
                return NotFound("TodoItem not found");

            var title = _todoItemRepository.GetTodoItemTitleById(id);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(title);
        }

        [HttpGet("{id}/description")]
        [ProducesResponseType(200, Type = typeof(string))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetTodoItemDescriptionById(int id)
        {
            if (!_todoItemRepository.IsTodoItemExistsById(id))
                return NotFound("TodoItem not found");

            var description = _todoItemRepository.GetTodoItemDescriptionById(id);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(description);
        }

        [HttpGet("{id}/todo-lists")]
        [ProducesResponseType(200, Type = typeof(TodoList))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult GetProjectByTodoListId(int id)
        {
            if (!_todoItemRepository.IsTodoItemExistsById(id))
                return NotFound("TodoItem not found");

            var todoList = _todoItemRepository.GetTodoListByTodoItemId(id);
            var todoListDto = _mapper.Map<TodoListDto>(todoList);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(todoListDto);
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public IActionResult CreateTodoList([FromQuery] int todoListId,[FromBody] TodoItemDto todoItemCreate)
        {
            if (!_todoListrepository.IsTodoListExistsById(todoListId))
                return NotFound("TodoList not found");

            if (todoItemCreate == null)
                return BadRequest(ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var todoItemMap = _mapper.Map<TodoItem>(todoItemCreate);

            todoItemMap.TodoList = _todoListrepository.GetTodoListById(todoListId);

            if (!_todoItemRepository.CreateTodoItem(todoItemMap))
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
        public IActionResult UpdateProject(int id,[FromQuery] int todoListId, [FromBody] TodoItemDto todoitemUpdate)
        {
            if (todoitemUpdate == null)
                return BadRequest(ModelState);

            if (id != todoitemUpdate.Id)
                return NotFound(ModelState);

            if (!_todoListrepository.IsTodoListExistsById(todoListId))
                return NotFound("TodoList not found");

            if (!_todoItemRepository.IsTodoItemExistsById(id))
                return NotFound("TodoItem not found");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var todoItemMap = _mapper.Map<TodoItem>(todoitemUpdate);

            todoItemMap.TodoList = _todoListrepository.GetTodoListById(todoListId);

            if (!_todoItemRepository.UpdateTodoItem(todoItemMap))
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
            if (!_todoItemRepository.IsTodoItemExistsById(id))
                return NotFound("TodoItem not found");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var todoItemDelete = _todoItemRepository.GetTodoItemById(id);

            if (!_todoItemRepository.RemoveTodoItem(todoItemDelete))
            {
                ModelState.AddModelError("", "Something went wrong");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
