using Microsoft.EntityFrameworkCore;
using WorkersApp.Models;

namespace WorkersApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Worker> Workers => Set<Worker>();
}