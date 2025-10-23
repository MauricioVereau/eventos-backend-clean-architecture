using EventosBackend.Application.Dtos;
using EventosBackend.Application.IServices;
using Microsoft.AspNetCore.Mvc;

namespace EventosBackend.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventoController : ControllerBase
    {
        private readonly IEventoService _eventoService;
        public EventoController(IEventoService eventoService)
        {
            _eventoService = eventoService;
        }

        [HttpGet]
        public IActionResult GetEventos()
        {
            var eventos = _eventoService.GetEventos();
            return Ok(eventos);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetEventoById(int id)
        {
            var evento = _eventoService.GetEvento(id);
            if (evento == null)
            {
                return NotFound($"El evento con Id {id} no fue encontrado.");
            }
            return Ok(evento);
        }

        [HttpPost]
        public IActionResult CreateEvento([FromBody] CreateEventoDto createEventoDto)
        {
            if (!_eventoService.CreateEvento(createEventoDto)) return StatusCode(500, "Ocurrió un error al crear el evento.");

            return Ok("Evento creado exitosamente.");
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateEvento(int id, [FromBody] CreateEventoDto updateEventoDto)
        {
            if (!_eventoService.UpdateEvento(id, updateEventoDto)) return NotFound($"El evento con Id {id} no fue encontrado o ocurrió un error al actualizar.");

            return NoContent();
        }
        
        [HttpDelete("{id:int}")]
        public IActionResult DeleteEvento(int id)
        {
            if (!_eventoService.DeleteEvento(id)) return NotFound($"El evento con Id {id} no fue encontrado o ocurrió un error al eliminar.");

            return NoContent();
        }

    }
}
