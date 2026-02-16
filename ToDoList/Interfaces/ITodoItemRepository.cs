using ToDoList.Models;

namespace ToDoList.Interfaces
{
    public interface ITodoItemRepository
    {
        ICollection<TodoItem> GetAllTodoItems();
        TodoItem GetTodoItemById(int id);
        TodoItem GetTodoItemByTitle(string title);
        bool IsTodoItemExistsById(int id);
        string GetTodoItemTitleById(int id);
        string GetTodoItemDescriptionById(int id);
        TodoList GetTodoListByTodoItemId(int id);
        bool CreateTodoItem(TodoItem todoItem);
        bool UpdateTodoItem(TodoItem todoItem);
        bool RemoveTodoItem(TodoItem todoItem);
        bool Save();
    }
}
