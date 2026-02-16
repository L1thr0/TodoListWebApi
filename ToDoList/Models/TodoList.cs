namespace ToDoList.Models
{
    public class TodoList
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public bool IsCompleted { get; set; } = false;
        public ICollection<TodoItem>? TodoItems { get; set; }
        public required Project Project { get; set; }
    }
}
