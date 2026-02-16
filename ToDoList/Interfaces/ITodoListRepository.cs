using ToDoList.Models;

namespace ToDoList.Interfaces
{
    public interface ITodoListRepository
    {
        ICollection<TodoList> GetAllTodoLists();
        TodoList GetTodoListById(int id);
        TodoList GetTodoListByTitle(string title);
        bool IsTodoListExistsById(int id);
        string GetTodoListTitleById(int id);
        string GetTodoListDescriptionById(int id);
        ICollection<TodoItem> GetTodoItemsByTodoListId(int id);
        Project GetProjectByTodoListId(int id);
        bool CreateTodoList(TodoList todoList);
        bool UpdateTodoList(TodoList todoList);
        bool RemoveTodoList(TodoList todoList);
        bool Save();
    }
}
