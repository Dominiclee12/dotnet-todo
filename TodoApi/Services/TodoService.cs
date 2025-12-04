using System;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Dtos;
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
