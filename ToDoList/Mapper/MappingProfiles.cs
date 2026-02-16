using AutoMapper;
using ToDoList.Dto;
using ToDoList.Models;

namespace ToDoList.Mapper
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Project, ProjectDto>();
            CreateMap<ProjectDto, Project>();

            CreateMap<User, UserDto>();
            CreateMap<UserDto, User>();
            CreateMap<CreateUserDto, User>();
            CreateMap<RegisterUserDto, User>();

            CreateMap<TodoList, TodoListDto>();
            CreateMap<TodoListDto, TodoList>();

            CreateMap<TodoItem, TodoItemDto>();
            CreateMap<TodoItemDto, TodoItem>();
        }
    }
}
