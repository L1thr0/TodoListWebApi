using ToDoList.Models;

namespace ToDoList.Interfaces
{
    public interface IUserRepository
    {
        ICollection<User> GetAllUsers();
        User GetUserById(int id);
        User GetUserByName(string name);
        bool IsUserExistsById(int id);
        string GetUserNameById(int id);
        string GetUserEmailById(int id);
        ICollection<Project> GetProjectsByUserId(int id);
        bool CreateUser(int projectId,User user);
        bool CreateUser(User user);
        bool AddUserToProject(int projectId, User user);
        bool UpdateUser(User user);
        bool RemoveUser(User user);
        bool Save();
    }
}
