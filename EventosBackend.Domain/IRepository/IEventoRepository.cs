using EventosBackend.Domain.Entities;

namespace EventosBackend.Domain.IRepository;

public interface IEventoRepository
{
    ICollection<Evento> GetEventos();
    Evento? GetEvento(int id);
    bool EventoExists(int id);
    bool EventoExists(string nombre);
    bool CreateEvento(Evento evento);
    bool UpdateEvento(Evento evento);
    bool DeleteEvento(int id);
    bool Save();
}
