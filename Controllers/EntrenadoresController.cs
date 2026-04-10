using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using GymAdministracion.Models;

namespace GymAdministracion.Controllers
{
    [Route("api/entrenadores")]
    [ApiController]

    // [Authorize] 
    public class EntrenadoresController : ControllerBase
    {
        private readonly GymAdminContext _context;

        public EntrenadoresController(GymAdminContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Entrenadore>>> GetEntrenadores()
        {
            return await _context.Entrenadores.ToListAsync();
        }

        [HttpPost]
        // [Authorize(Roles = "ADMIN")] 
        public async Task<ActionResult<Entrenadore>> PostEntrenador(Entrenadore entrenador)
        {
            _context.Entrenadores.Add(entrenador);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEntrenadores", new { id = entrenador.EntrenadorId }, entrenador);
        }
    }
}