using DSW_3P_PR03.Models;
using DSW_3P_PR03.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_3P_PR03.Controllers;

[ApiController]
[Route("api/personajes")]
[Authorize]
public class PersonajesController(IPersonajeService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<Personaje>), StatusCodes.Status200OK)]
    public ActionResult<List<Personaje>> ObtenerTodos() =>
        Ok(service.ObtenerTodos());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Personaje), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Personaje> ObtenerPorId(int id)
    {
        var personaje = service.ObtenerPorId(id);
        return personaje is null
            ? NotFound(new { mensaje = "No se encontró el personaje." })
            : Ok(personaje);
    }

    [HttpGet("videojuego/{nombre}")]
    [ProducesResponseType(typeof(List<Personaje>), StatusCodes.Status200OK)]
    public ActionResult<List<Personaje>> ObtenerPorVideojuego(string nombre) =>
        Ok(service.ObtenerPorVideojuego(nombre));

    [HttpGet("nivel/{nivel:int}")]
    [ProducesResponseType(typeof(List<Personaje>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<List<Personaje>> ObtenerNivelMinimo(int nivel)
    {
        try { return Ok(service.ObtenerNivelMinimo(nivel)); }
        catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }

    [HttpPost]
    [ProducesResponseType(typeof(Personaje), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Personaje> Registrar([FromBody] Personaje personaje)
    {
        try
        {
            var creado = service.Registrar(personaje);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }
        catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Actualizar(int id, [FromBody] Personaje personaje)
    {
        try
        {
            return service.Actualizar(id, personaje)
                ? NoContent()
                : NotFound(new { mensaje = "No se encontró el personaje." });
        }
        catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Eliminar(int id) =>
        service.Eliminar(id)
            ? NoContent()
            : NotFound(new { mensaje = "No se encontró el personaje." });
}