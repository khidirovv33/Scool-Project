using Microsoft.EntityFrameworkCore;
using _3DEducation.Domain.Entities;

namespace _3DEducation.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Continent> Continents { get; }
    DbSet<Country> Countries { get; }
    DbSet<City> Cities { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
