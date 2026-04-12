using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using GymAdministracion.Models;

namespace GymAdministracion.Controllers
{
    [Route("api/entrenadores")]
    [ApiController]

    public class EntrenadoresController : ControllerBase
    {
        private readonly GymAdminContext _context;

        public EntrenadoresController(GymAdminContext context)
        {
            _context = context;
        }
        
        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Entrenadores>>> GetEntrenadores()
        {
            return await _context.Entrenadores.ToListAsync();
        }
        
        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<Entrenadores>> PostEntrenador(Entrenadores entrenador)
        {
            _context.Entrenadores.Add(entrenador);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEntrenadores", new { id = entrenador.EntrenadorId }, entrenador);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEntrenador(int id, Entrenadores entrenador)
        {
           
            if (id != entrenador.EntrenadorId)
            {
                return BadRequest("El ID de la ruta no coincide con el ID del entrenador.");
            }

            _context.Entry(entrenador).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EntrenadorExists(id))
                {
                    return NotFound($"No se encontró ningún entrenador con el ID {id}");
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
        public async Task<IActionResult> DeleteEntrenador(int id)
        {
            var entrenador = await _context.Entrenadores.FindAsync(id);
            if (entrenador == null)
            {
                return NotFound($"No se encontró ningún entrenador con el ID {id}");
            }

            _context.Entrenadores.Remove(entrenador);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }

        private bool EntrenadorExists(int id)
        {
            return _context.Entrenadores.Any(e => e.EntrenadorId == id);
        }
    }
}