using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Data;

public class TodoContext : DbContext
{
    public TodoContext(DbContextOptions<TodoContext> options) : base(options)
    {
    }

    public DbSet<TodoItem> TodoItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed initial data
        modelBuilder.Entity<TodoItem>().HasData(
            new TodoItem { Id = 1, Name = "Welcome to Docker Project", CreatedAt = DateTime.UtcNow },
            new TodoItem { Id = 2, Name = "Vue.js + ASP.NET Core + SQL Server", CreatedAt = DateTime.UtcNow }
        );
    }
}
