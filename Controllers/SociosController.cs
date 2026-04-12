using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymAdministracion.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymAdministracion.Controllers
{
    [Route("api/socios")]
    [ApiController]
    public class SociosController : ControllerBase
    {
        private readonly GymAdminContext _context;

        public SociosController(GymAdminContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Socio>>> GetSocios()
        {
            return await _context.Socios.ToListAsync();
        }
        
        [Authorize(Roles = "ADMIN,SOCIO,ENTRENADORES")]
        [HttpGet("{id}")]
        public async Task<ActionResult<Socio>> GetSocio(int id)
        {
            var socio = await _context.Socios.FindAsync(id);

            if (socio == null)
            {
                return NotFound(new { mensaje = $"No se encontró un socio con el ID {id}" });
            }

            return socio;
        }
        
        [Authorize(Roles = "ADMIN")]
        [HttpPost]
         
        public async Task<ActionResult<Socio>> PostSocio(Socio socio)
        {
            _context.Socios.Add(socio);
            await _context.SaveChangesAsync();

            // Retorna un 201 Created y la ruta para consultar el nuevo socio
            return CreatedAtAction(nameof(GetSocio), new { id = socio.SocioId }, socio);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        
        public async Task<IActionResult> PutSocio(int id, Socio socio)
        {
            if (id != socio.SocioId)
            {
                return BadRequest(new { mensaje = "El ID de la ruta no coincide con el ID del socio." });
            }

            _context.Entry(socio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SocioExists(id))
                {
                    return NotFound(new { mensaje = $"No se encontró un socio con el ID {id}" });
                }
                else
                {
                    throw; 
                }
            }

            return NoContent(); 
        }
        
        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        
        public async Task<IActionResult> DeleteSocio(int id)
        {
            var socio = await _context.Socios.FindAsync(id);
            if (socio == null)
            {
                return NotFound(new { mensaje = $"No se encontró un socio con el ID {id}" });
            }

            _context.Socios.Remove(socio);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }

     
        private bool SocioExists(int id)
        {
            return _context.Socios.Any(e => e.SocioId == id);
        }
    }
}