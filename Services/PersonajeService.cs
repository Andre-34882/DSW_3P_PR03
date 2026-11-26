using DSW_3P_PR03.Models;
using DSW_3P_PR03.Repositories;

namespace DSW_3P_PR03.Services;

public class PersonajeService(IPersonajeRepository repository) : IPersonajeService
{
    public List<Personaje> ObtenerTodos() => repository.ObtenerTodos();

    public Personaje? ObtenerPorId(int id) =>
        id > 0 ? repository.ObtenerPorId(id) : null;

    public List<Personaje> ObtenerPorVideojuego(string nombre) =>
        repository.ObtenerPorVideojuego(nombre);

    public List<Personaje> ObtenerNivelMinimo(int nivel)
    {
        if (nivel is < 1 or > 100)
            throw new ArgumentException("El nivel de búsqueda debe estar entre 1 y 100.");

        return repository.ObtenerNivelMinimo(nivel);
    }

    public Personaje Registrar(Personaje personaje)
    {
        Validar(personaje);
        personaje.Id = 0;
        personaje.Disponible = true;
        return repository.Agregar(personaje);
    }

    public bool Actualizar(int id, Personaje personaje)
    {
        Validar(personaje);
        return repository.Actualizar(id, personaje);
    }

    public bool Eliminar(int id) =>
        id > 0 && repository.Eliminar(id);

    private static void Validar(Personaje? personaje)
    {
        if (personaje is null)
            throw new ArgumentException("Los datos del personaje son obligatorios.");

        if (string.IsNullOrWhiteSpace(personaje.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(personaje.Videojuego))
            throw new ArgumentException("El videojuego es obligatorio.");
        if (string.IsNullOrWhiteSpace(personaje.Clase))
            throw new ArgumentException("La clase es obligatoria.");
        if (personaje.Nivel is < 1 or > 100)
            throw new ArgumentException("El nivel debe estar entre 1 y 100.");
        if (personaje.Poder <= 0)
            throw new ArgumentException("El poder debe ser mayor que cero.");
        if (!Uri.TryCreate(personaje.ImagenUrl, UriKind.Absolute, out var imagenUri) ||
            (imagenUri.Scheme != Uri.UriSchemeHttp && imagenUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("ImagenUrl debe ser una URL absoluta válida con HTTP o HTTPS.");
        }

        personaje.Nombre = personaje.Nombre.Trim();
        personaje.Videojuego = personaje.Videojuego.Trim();
        personaje.Clase = personaje.Clase.Trim();
        personaje.ImagenUrl = personaje.ImagenUrl.Trim();
    }
}