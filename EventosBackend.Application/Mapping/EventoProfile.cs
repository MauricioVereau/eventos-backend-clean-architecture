using AutoMapper;
using EventosBackend.Application.Dtos;
using EventosBackend.Domain.Entities;

namespace EventosBackend.Application.Mapping;

public class EventoProfile : Profile
{
    public EventoProfile()
    {
        CreateMap<Evento, EventoDto>().ReverseMap();
        CreateMap<Evento, CreateEventoDto>().ReverseMap();
    }

}
