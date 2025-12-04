using System;
using TodoApi.Dtos;
using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<IEnumerable<Todo>> GetTodosAsync();
    Task<Todo> CreateTodoAsync(string title);
    Task<Todo> UpdateTodoAsync(int id, TodoUpdateDto todo);
    Task<Todo> DeleteTodoAsync(int id);
}
