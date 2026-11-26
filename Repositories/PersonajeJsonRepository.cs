using System.Text.Json;
using DSW_3P_PR03.Models;

namespace DSW_3P_PR03.Repositories;

public class PersonajeJsonRepository : IPersonajeRepository
{
    private readonly string _rutaArchivo;
    private readonly object _lock = new();
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public PersonajeJsonRepository(IWebHostEnvironment environment)
    {
        var directorio = Path.Combine(environment.ContentRootPath, "Data");
        Directory.CreateDirectory(directorio);
        _rutaArchivo = Path.Combine(directorio, "personajes.json");

        if (!File.Exists(_rutaArchivo))
            File.WriteAllText(_rutaArchivo, "[]");
    }

    public List<Personaje> ObtenerTodos()
    {
        lock (_lock) return Leer();
    }

    public Personaje? ObtenerPorId(int id)
    {
        lock (_lock) return Leer().FirstOrDefault(p => p.Id == id);
    }

    public List<Personaje> ObtenerPorVideojuego(string nombre)
    {
        lock (_lock)
        {
            return Leer()
                .Where(p => p.Videojuego.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public List<Personaje> ObtenerNivelMinimo(int nivel)
    {
        lock (_lock) return Leer().Where(p => p.Nivel >= nivel).ToList();
    }

    public Personaje Agregar(Personaje personaje)
    {
        lock (_lock)
        {
            var personajes = Leer();
            personaje.Id = personajes.Count == 0 ? 1 : personajes.Max(p => p.Id) + 1;
            personajes.Add(personaje);
            Guardar(personajes);
            return personaje;
        }
    }

    public bool Actualizar(int id, Personaje actualizado)
    {
        lock (_lock)
        {
            var personajes = Leer();
            var indice = personajes.FindIndex(p => p.Id == id);
            if (indice < 0) return false;

            actualizado.Id = id;
            personajes[indice] = actualizado;
            Guardar(personajes);
            return true;
        }
    }

    public bool Eliminar(int id)
    {
        lock (_lock)
        {
            var personajes = Leer();
            var existente = personajes.FirstOrDefault(p => p.Id == id);
            if (existente is null) return false;

            personajes.Remove(existente);
            Guardar(personajes);
            return true;
        }
    }

    private List<Personaje> Leer()
    {
        var json = File.ReadAllText(_rutaArchivo);
        return JsonSerializer.Deserialize<List<Personaje>>(json, JsonOptions) ?? [];
    }

    private void Guardar(List<Personaje> personajes)
    {
        var rutaTemporal = _rutaArchivo + ".tmp";
        File.WriteAllText(rutaTemporal, JsonSerializer.Serialize(personajes, JsonOptions));
        File.Move(rutaTemporal, _rutaArchivo, overwrite: true);
    }
}