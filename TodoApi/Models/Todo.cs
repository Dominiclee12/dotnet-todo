using System;

namespace TodoApi.Models;

public class Todo
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Completed { get; set; } = false;

    // Foreign key
    public Guid UserId { get; set; }

    // Navigation property
    public User User { get; set; }
}
