using ApiFormularioAndroid.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiFormularioAndroid.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Persona> Personas => Set<Persona>();
}