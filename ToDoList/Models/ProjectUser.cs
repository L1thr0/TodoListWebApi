namespace ToDoList.Models
{
    public class ProjectUser
    {
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public required Project Project { get; set; }
        public required User User { get; set; }
    }
}
