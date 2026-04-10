using Microsoft.AspNetCore.Mvc;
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


        [HttpPost]
        // [Authorize(Roles = "ADMIN")]
        public IActionResult PostMembresia(Membresia membresia)
        {
            _context.Membresias.Add(membresia);
            _context.SaveChanges();
            return CreatedAtAction(nameof(PostMembresia), new { id = membresia.MembresiaId }, membresia);
        }
    }
}