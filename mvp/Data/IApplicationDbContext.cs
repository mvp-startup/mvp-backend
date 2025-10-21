using Microsoft.EntityFrameworkCore;
using mvp.Data.Entities;

namespace mvp.Data;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    int SaveChanges();
}