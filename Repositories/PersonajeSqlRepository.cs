using DSW_3P_PR03.Data;
using DSW_3P_PR03.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PR03.Repositories;

public class PersonajeSqlRepository(PersonajesDbContext context) : IPersonajeRepository
{
    public List<Personaje> ObtenerTodos() =>
        context.Personajes
            .AsNoTracking()
            .OrderBy(personaje => personaje.Id)
            .ToList();

    public Personaje? ObtenerPorId(int id) =>
        context.Personajes
            .AsNoTracking()
            .FirstOrDefault(personaje => personaje.Id == id);

    public List<Personaje> ObtenerPorVideojuego(string nombre)
    {
        var nombreNormalizado = nombre.Trim().ToLower();

        return context.Personajes
            .AsNoTracking()
            .Where(personaje => personaje.Videojuego.ToLower() == nombreNormalizado)
            .OrderBy(personaje => personaje.Id)
            .ToList();
    }

    public List<Personaje> ObtenerNivelMinimo(int nivel) =>
        context.Personajes
            .AsNoTracking()
            .Where(personaje => personaje.Nivel >= nivel)
            .OrderBy(personaje => personaje.Nivel)
            .ThenBy(personaje => personaje.Id)
            .ToList();

    public Personaje Agregar(Personaje personaje)
    {
        context.Personajes.Add(personaje);
        context.SaveChanges();
        return personaje;
    }

    public bool Actualizar(int id, Personaje actualizado)
    {
        var existente = context.Personajes.FirstOrDefault(personaje => personaje.Id == id);
        if (existente is null)
            return false;

        existente.Nombre = actualizado.Nombre;
        existente.Videojuego = actualizado.Videojuego;
        existente.Clase = actualizado.Clase;
        existente.Nivel = actualizado.Nivel;
        existente.Poder = actualizado.Poder;
        existente.Disponible = actualizado.Disponible;
        existente.ImagenUrl = actualizado.ImagenUrl;

        context.SaveChanges();
        return true;
    }

    public bool Eliminar(int id)
    {
        var existente = context.Personajes.FirstOrDefault(personaje => personaje.Id == id);
        if (existente is null)
            return false;

        context.Personajes.Remove(existente);
        context.SaveChanges();
        return true;
    }
}