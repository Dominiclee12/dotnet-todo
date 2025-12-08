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
        var userGuid = GetCurrentUserId();
        var todos = await context.Todos.Where(t => t.UserId == userGuid).OrderByDescending(t => t.Id).ToListAsync();

        return todos;
    }
    
    public async Task<Todo> CreateTodoAsync(string title)
    {
        // Getting the user claim id
        var userGuid = GetCurrentUserId();
        var newTodo = new Todo { Title = title, UserId = userGuid};

        context.Todos.Add(newTodo);
        await context.SaveChangesAsync();

        return newTodo;
    }

    public async Task<Todo> UpdateTodoAsync(int id, TodoUpdateDto request)
    {
        var userGuid = GetCurrentUserId();
        var updateTodo = await context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userGuid);

        if (updateTodo == null) return null;

        // if title is null, keep existing
        updateTodo.Title = string.IsNullOrWhiteSpace(request.Title) ? updateTodo.Title : request.Title;
        updateTodo.Completed = request.Completed;
        await context.SaveChangesAsync();

        return updateTodo;
    }

    public async Task<Todo> DeleteTodoAsync(int id)
    {
        var userGuid = GetCurrentUserId();
        var deleteTodo = await context.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userGuid);

        if (deleteTodo == null) return null;

        context.Todos.Remove(deleteTodo);
        await context.SaveChangesAsync();

        return deleteTodo;
    }

    private Guid GetCurrentUserId()
    {
        var userIdStr = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdStr) || !Guid.TryParse(userIdStr, out var userGuid))
        {
            throw new InvalidOperationException("User is not authenticated.");
        }
        return userGuid;
    }
}
