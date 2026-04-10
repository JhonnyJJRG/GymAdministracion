using Microsoft.AspNetCore.Mvc;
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

        [HttpPost]
        // [Authorize(Roles = "ADMIN")] 
        public IActionResult PostSocio(Socio socio)
        {
            _context.Socios.Add(socio);
            _context.SaveChanges();
            return CreatedAtAction(nameof(PostSocio), new { id = socio.SocioId }, socio);
        }
    }
}