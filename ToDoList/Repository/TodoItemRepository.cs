using ToDoList.Data;
using ToDoList.Interfaces;
using ToDoList.Models;

namespace ToDoList.Repository
{
    public class TodoItemRepository : ITodoItemRepository
    {
        private readonly DataContext _context;
        public TodoItemRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<TodoItem> GetAllTodoItems()
        {
            return _context.TodoItems.OrderBy(t => t.Id).ToList();
        }

        public TodoItem GetTodoItemById(int id)
        {
            return _context.TodoItems.Where(t => t.Id == id).First();
        }

        public TodoItem GetTodoItemByTitle(string title)
        {
            return _context.TodoItems.Where(t => t.Title == title).First();
        }

        public string GetTodoItemDescriptionById(int id)
        {
            return _context.TodoItems.Where(t => t.Id == id).First().Description;
        }

        public string GetTodoItemTitleById(int id)
        {
            return _context.TodoItems.Where(t => t.Id == id).First().Title;
        }

        public TodoList GetTodoListByTodoItemId(int id)
        {
            return _context.TodoItems
                .Where(t => t.Id == id)
                .Select(t => t.TodoList!)
                .First();
        }

        public bool IsTodoItemExistsById(int id)
        {
            return _context.TodoItems.Any(t => t.Id == id);
        }
        public bool CreateTodoItem(TodoItem todoItem)
        {
            _context.Add(todoItem);
            return Save();
        }
        public bool UpdateTodoItem(TodoItem todoItem)
        {
            _context.Update(todoItem);
            return Save();
        }
        public bool RemoveTodoItem(TodoItem todoItem)
        {
            _context.Remove(todoItem);
            return Save();
        }
        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0;
        }
    }
}
