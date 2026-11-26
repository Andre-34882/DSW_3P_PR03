using DSW_3P_PR03.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PR03.Data;

public class PersonajesDbContext(
    DbContextOptions<PersonajesDbContext> options) : DbContext(options)
{
    public DbSet<Personaje> Personajes => Set<Personaje>();
}