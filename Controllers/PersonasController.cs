using ApiFormularioAndroid.Data;
using ApiFormularioAndroid.Dtos;
using ApiFormularioAndroid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiFormularioAndroid.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonasController : ControllerBase
{
    private readonly AppDbContext _context;

    public PersonasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Persona>>> ObtenerPersonas()
    {
        var personas = await _context.Personas.ToListAsync();
        return Ok(personas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Persona>> ObtenerPersonaPorId(int id)
    {
        var persona = await _context.Personas.FindAsync(id);
        if (persona == null)
            return NotFound("Persona no encontrada");
        return Ok(persona);
    }

    [HttpPost]
    public async Task<ActionResult> CrearPersona([FromBody] CrearPersonaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Cedula) ||
            string.IsNullOrWhiteSpace(dto.Nombre) ||
            string.IsNullOrWhiteSpace(dto.Apellido) ||
            string.IsNullOrWhiteSpace(dto.Celular) ||
            string.IsNullOrWhiteSpace(dto.Correo) ||
            string.IsNullOrWhiteSpace(dto.Contrasena))
        {
            return BadRequest("Todos los campos son obligatorios");
        }

        var existeCedula = await _context.Personas
            .AnyAsync(p => p.Cedula == dto.Cedula);
        if (existeCedula)
            return BadRequest("Ya existe una persona con esa cédula");

        var existeCorreo = await _context.Personas
            .AnyAsync(p => p.Correo == dto.Correo);
        if (existeCorreo)
            return BadRequest("Ya existe una persona con ese correo");

        var persona = new Persona
        {
            Cedula = dto.Cedula,
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Celular = dto.Celular,
            Correo = dto.Correo,
            Contrasena = dto.Contrasena
        };

        _context.Personas.Add(persona);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Persona registrada correctamente",
            nombre = persona.Nombre,
            correo = persona.Correo
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Correo) ||
            string.IsNullOrWhiteSpace(dto.Contrasena))
        {
            return BadRequest("Correo y contraseña son obligatorios");
        }

        var persona = await _context.Personas
            .FirstOrDefaultAsync(p => p.Correo == dto.Correo &&
                                      p.Contrasena == dto.Contrasena);

        if (persona == null)
            return Unauthorized("Credenciales incorrectas");

        return Ok(new
        {
            mensaje = "Login exitoso",
            nombre = persona.Nombre,
            correo = persona.Correo
        });
    }
}