using Microsoft.EntityFrameworkCore;
using MyAcademy_SignalR.Models;

namespace MyAcademy_SignalR.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
    }
}
