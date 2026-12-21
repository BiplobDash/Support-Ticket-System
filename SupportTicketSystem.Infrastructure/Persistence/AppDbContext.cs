using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Application.Interfaces;

namespace SupportTicketSystem.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : 
        DbContext(options), IUnitOfWork
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
