using Microsoft.EntityFrameworkCore;
using ToDoList.Models;

namespace ToDoList.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Tarea> Tareas { get; set; }  

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

    }
}
