namespace ToDoList.Models
{
    public class Project
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public ICollection<TodoList>? TodoLists { get; set; }
        public ICollection<ProjectUser>? ProjectUsers { get; set; }
    }
}
