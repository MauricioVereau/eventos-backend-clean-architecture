using AutoMapper;
using EventosBackend.Application.Dtos;
using EventosBackend.Application.IServices;
using EventosBackend.Domain.Entities;
using EventosBackend.Domain.IRepository;

namespace EventosBackend.Application.Services;

public class EventoService : IEventoService
{
    private readonly IEventoRepository _eventoRepository;
    private readonly IMapper _mapper;

    public EventoService(IEventoRepository eventoRepository, IMapper mapper)
    {
        _eventoRepository = eventoRepository;
        _mapper = mapper;
    }

    public IEnumerable<EventoDto> GetEventos()
    {
        var eventos = _eventoRepository.GetEventos();
        return _mapper.Map<IEnumerable<EventoDto>>(eventos);
    }

    public EventoDto? GetEvento(int id)
    {
        var evento = _eventoRepository.GetEvento(id);

        return evento == null ? null : _mapper.Map<EventoDto>(evento);
    }

    public bool CreateEvento(CreateEventoDto createEventoDto)
    {
        var evento = _mapper.Map<Evento>(createEventoDto);
        return _eventoRepository.CreateEvento(evento);
    }

    public bool UpdateEvento(int id, CreateEventoDto updateEventoDto)
    {
        if (!_eventoRepository.EventoExists(id)) return false;

        var evento = _mapper.Map<Evento>(updateEventoDto);
        evento.Id = id;
        return _eventoRepository.UpdateEvento(evento);
    }

    public bool DeleteEvento(int id)
    {
        if (!_eventoRepository.EventoExists(id)) return false;

        return _eventoRepository.DeleteEvento(id);
    }

}
