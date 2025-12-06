using System;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Dtos;
using TodoApi.Models;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly AppDbContext context;
    private readonly IHttpContextAccessor httpContextAccessor;

    public TodoService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        this.context = context;
        this.httpContextAccessor = httpContextAccessor;
    }
    
    public async Task<IEnumerable<Todo>> GetTodosAsync()
    {
        var userId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var parseToGuid = Guid.Parse(userId);

        var todos = await context.Todos.Where(t => t.UserId == parseToGuid).ToListAsync();

        return todos;
    }
    
    public async Task<Todo> CreateTodoAsync(string title)
    {
        // Getting the user claim id
        var userId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var parseToGuid = Guid.Parse(userId);
        
        var newTodo = new Todo { Title = title, UserId = parseToGuid};

        context.Todos.Add(newTodo);
        await context.SaveChangesAsync();

        return newTodo;
    }

    public async Task<Todo> UpdateTodoAsync(int id, TodoUpdateDto request)
    {
        var updateTodo = await context.Todos.FindAsync(id);

        if (updateTodo == null)
            return null;

        // if title is null, keep existing
        updateTodo.Title = string.IsNullOrWhiteSpace(request.Title) ? updateTodo.Title : request.Title;
        updateTodo.Completed = request.Completed;
        await context.SaveChangesAsync();

        return updateTodo;
    }

    public async Task<Todo> DeleteTodoAsync(int id)
    {
        var deleteTodo = await context.Todos.FindAsync(id);

        if (deleteTodo == null)
            return null;

        context.Todos.Remove(deleteTodo);
        await context.SaveChangesAsync();

        return deleteTodo;
    }
}
