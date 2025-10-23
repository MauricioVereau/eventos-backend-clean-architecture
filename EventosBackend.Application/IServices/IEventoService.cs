using EventosBackend.Application.Dtos;

namespace EventosBackend.Application.IServices;

public interface IEventoService
{
    IEnumerable<EventoDto> GetEventos();
    EventoDto? GetEvento(int id);
    bool CreateEvento(CreateEventoDto createEventoDto);
    bool UpdateEvento(int id, CreateEventoDto updateEventoDto);
    bool DeleteEvento(int id);
    
}
