using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Repositories
{
    public class Repository<T>(AppDbContext context) : IRepository<T> where T : class
    {
        protected readonly DbSet<T> Set = context.Set<T>();   

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await Set.FindAsync([id], ct);

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
            => await Set.AsNoTracking().ToListAsync(ct);

        public async Task AddAsync(T entity, CancellationToken ct = default)
            => await Set.AddAsync(entity, ct);                

        public void Update(T entity) => Set.Update(entity);
        public void Remove(T entity) => Set.Remove(entity);
    }
}
