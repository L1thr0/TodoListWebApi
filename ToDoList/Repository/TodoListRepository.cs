using ToDoList.Data;
using ToDoList.Interfaces;
using ToDoList.Models;

namespace ToDoList.Repository
{
    public class TodoListRepository : ITodoListRepository
    {
        private readonly DataContext _context;
        public TodoListRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<TodoList> GetAllTodoLists()
        {
            return _context.TodoLists.OrderBy(t => t.Id).ToList();
        }

        public Project GetProjectByTodoListId(int id)
        {
            return _context.TodoLists
                .Where(t => t.Id == id)
                .Select(t => t.Project)
                .First();
        }

        public ICollection<TodoItem> GetTodoItemsByTodoListId(int id)
        {
            return _context.TodoLists
                .Where(t => t.Id == id)
                .SelectMany(t => t.TodoItems!)
                .ToList();
        }

        public TodoList GetTodoListById(int id)
        {
            return _context.TodoLists.Where(t => t.Id == id).First();
        }

        public TodoList GetTodoListByTitle(string title)
        {
            return _context.TodoLists.Where(t => t.Title == title).First();
        }

        public string GetTodoListDescriptionById(int id)
        {
            return _context.TodoLists.Where(t => t.Id == id).First().Description;
        }

        public string GetTodoListTitleById(int id)
        {
            return _context.TodoLists.Where(t => t.Id == id).First().Title;
        }

        public bool IsTodoListExistsById(int id)
        {
            return _context.TodoLists.Any(t => t.Id == id);
        }
        public bool CreateTodoList(TodoList todoList)
        {
            _context.Add(todoList);
            return Save();
        }
        public bool UpdateTodoList(TodoList todoList)
        {
            _context.Update(todoList);
            return Save();
        }
        public bool RemoveTodoList(TodoList todoList)
        {
            _context.Remove(todoList);
            return Save();
        }
        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0;
        }
    }
}
