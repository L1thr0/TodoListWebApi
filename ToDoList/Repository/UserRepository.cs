using ToDoList.Data;
using ToDoList.Interfaces;
using ToDoList.Models;

namespace ToDoList.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DataContext _context;

        public UserRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<User> GetAllUsers()
        {
            return _context.Users.OrderBy(u => u.Id).ToList();
        }

        public ICollection<Project> GetProjectsByUserId(int id)
        {
            return _context.ProjectUsers
                .Where(pu => pu.UserId == id)
                .Select(pu => pu.Project)
                .ToList();
        }

        public User GetUserById(int id)
        {
            return _context.Users.Where(u => u.Id == id).First();
        }

        public User GetUserByName(string name)
        {
            return _context.Users.Where(u => u.Name == name).First();
        }

        public string GetUserEmailById(int id)
        {
            return _context.Users.Where(u => u.Id == id).First().Email;
        }

        public string GetUserNameById(int id)
        {
            return _context.Users.Where(u => u.Id == id).First().Name;
        }

        public bool IsUserExistsById(int id)
        {
            return _context.Users.Any(u => u.Id == id);
        }

        public bool CreateUser(int projectId,User user)
        {
            var projectUserEntity = _context.Projects.Where(p => p.Id == projectId).First();
            var projectUser = new ProjectUser
            {
                Project = projectUserEntity,
                User = user,
            };
            _context.Add(projectUser);
            CreateUser(user);
            return Save();
        }

        public bool CreateUser(User user)
        {
            _context.Add(user);
            return Save();
        }

        public bool AddUserToProject(int projectId, User user)
        {
            var projectUserEntity = _context.Projects.Where(p => p.Id == projectId).First();
            var projectUser = new ProjectUser
            {
                Project = projectUserEntity,
                User = user,
            };
            _context.Add(projectUser);
            return Save();
        }
        public bool UpdateUser(User user)
        {
            _context.Update(user);
            return Save();
        }
        public bool RemoveUser(User user)
        {
            _context.Remove(user);
            return Save();
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0;
        }
    }
}
