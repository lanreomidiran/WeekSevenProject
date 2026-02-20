using Microsoft.EntityFrameworkCore;
using WeekSevenProject.Models;

namespace WeekSevenProject.Data
{
    public class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
    {
        public DbSet<Todo> Todos => Set<Todo>();
    }
}

