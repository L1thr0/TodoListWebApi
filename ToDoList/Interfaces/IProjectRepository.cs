using ToDoList.Models;

namespace ToDoList.Interfaces
{
    public interface IProjectRepository
    {
        ICollection<Project> GetAllProjects();
        Project GetProjectById(int id);
        Project GetProjectByTitle(string title);
        bool IsProjectExistsById(int id);
        string GetProjectTitleById(int id);
        string GetProjectDescriptionById(int id);
        ICollection<TodoList> GetProjectTodoListsById(int id);
        ICollection<User> GetUsersByProjectId(int id);
        bool CreateProject(int userId,Project project);
        bool AddProjectToUser(int userId, Project project);
        bool UpdateProject(Project project);
        bool RemoveProject(Project project);
        bool Save();
    }
}
