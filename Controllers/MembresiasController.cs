using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymAdministracion.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymAdministracion.Controllers
{
    [Route("api/membresias")]
    [ApiController]
    public class MembresiasController : ControllerBase
    {
        private readonly GymAdminContext _context;

        public MembresiasController(GymAdminContext context)
        {
            _context = context;
        }
        
        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Membresia>>> GetMembresias()
        {
            return await _context.Membresias.ToListAsync();
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<Membresia>> PostMembresia(Membresia membresia)
        {
            _context.Membresias.Add(membresia);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(PostMembresia), new { id = membresia.MembresiaId }, membresia);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMembresia(int id, Membresia membresia)
        {
            if (id != membresia.MembresiaId)
            {
                return BadRequest("El ID de la ruta no coincide con el ID de la membresía.");
            }

            _context.Entry(membresia).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MembresiaExists(id))
                {
                    return NotFound($"No se encontró ninguna membresía con el ID {id}");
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
        public async Task<IActionResult> DeleteMembresia(int id)
        {
            var membresia = await _context.Membresias.FindAsync(id);
            if (membresia == null)
            {
                return NotFound($"No se encontró ninguna membresía con el ID {id}");
            }

            _context.Membresias.Remove(membresia);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MembresiaExists(int id)
        {
            return _context.Membresias.Any(e => e.MembresiaId == id);
        }
    }
}