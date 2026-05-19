using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaBackend.Interfaces;

namespace PruebaTecnicaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonasController : ControllerBase
    {
        private readonly IPersonaRepository _personaRepository;

        public PersonasController(IPersonaRepository personaRepository)
        {
            _personaRepository = personaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetPersonas()
        {
            try
            {
                var personas = await _personaRepository.GetPersonasAsync(10);
                return Ok(personas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

    }
}
