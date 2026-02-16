using ToDoList.Data;
using ToDoList.Interfaces;
using ToDoList.Models;

namespace ToDoList.Repository
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly DataContext _context;
        public ProjectRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<Project> GetAllProjects()
        {
            return _context.Projects.OrderBy(p => p.Id).ToList();
        }

        public Project GetProjectById(int id)
        {
            return _context.Projects.Where(p => p.Id == id).First();
        }

        public bool IsProjectExistsById(int id)
        {
            return _context.Projects.Any(p => p.Id == id);
        }

        public string GetProjectTitleById(int id)
        {
            return _context.Projects.Where(p => p.Id == id).First().Title;
        }

        public string GetProjectDescriptionById(int id)
        {
            return _context.Projects.Where(p => p.Id == id).First().Description;
        }

        public Project GetProjectByTitle(string title)
        {
            return _context.Projects.Where(p => p.Title == title).First();
        }

        public ICollection<TodoList> GetProjectTodoListsById(int id)
        {
            return _context.Projects
                .Where(p => p.Id == id)
                .SelectMany(p => p.TodoLists!)
                .ToList();
        }

        public ICollection<User> GetUsersByProjectId(int id)
        {
            return _context.ProjectUsers
                .Where(pu => pu.ProjectId == id)
                .Select(pu => pu.User)
                .ToList();
        }

        public bool CreateProject(int userId, Project project)
        {
            var projectUserEntity = _context.Users.Where(p => p.Id == userId).First();
            var projectUser = new ProjectUser
            {
                Project = project,
                User = projectUserEntity,
            };
            _context.Add(projectUser);
            _context.Add(project);
            return Save();
        }

        public bool AddProjectToUser(int userId, Project project)
        {
            var projectUserEntity = _context.Users.Where(p => p.Id == userId).First();
            var projectUser = new ProjectUser
            {
                Project = project,
                User = projectUserEntity,
            };
            _context.Add(projectUser);
            return Save();
        }

        public bool UpdateProject(Project project)
        {
            _context.Update(project);
            return Save();
        }

        public bool RemoveProject(Project project)
        {
            _context.Remove(project);
            return Save();
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0;
        }
    }
}
