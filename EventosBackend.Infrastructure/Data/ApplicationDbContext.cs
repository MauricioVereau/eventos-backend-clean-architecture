using Microsoft.EntityFrameworkCore;
using EventosBackend.Domain.Entities;

namespace EventosBackend.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Evento> Eventos { get; set; }

}
