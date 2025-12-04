using System;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly AppDbContext context;

    public TodoService(AppDbContext context)
    {
        this.context = context;
    }
    
    public async Task<IEnumerable<Todo>> GetTodosAsync()
    {
        var todos = await context.Todos.ToListAsync();

        return todos;
    }
    
    public async Task<Todo> CreateTodoAsync(string title)
    {
        var newTodo = new Todo { Title = title };

        context.Todos.Add(newTodo);
        await context.SaveChangesAsync();

        return newTodo;
    }
}
