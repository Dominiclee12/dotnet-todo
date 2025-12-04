using System;
using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<Todo> CreateTodoAsync(string title);
}
