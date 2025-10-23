using EventosBackend.Domain.Entities;
using EventosBackend.Domain.IRepository;
using EventosBackend.Infrastructure.Data;

namespace EventosBackend.Infrastructure.Repository;

public class EventoRepository : IEventoRepository
{
    public readonly ApplicationDbContext _db;

    public EventoRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public bool CreateEvento(Evento evento)
    {
        _db.Eventos.Add(evento);
        return Save();  
    }

    public bool DeleteEvento(int id)
    {
        _db.Eventos.Remove(GetEvento(id)!);
        return Save();
    }

    public bool EventoExists(int id)
    {
        return _db.Eventos.Any( e => e.Id == id);
    }

    public bool EventoExists(string nombre)
    {
        return _db.Eventos.Any( e => e.Nombre == nombre);
    }

    public Evento? GetEvento(int id)
    {
        return _db.Eventos.FirstOrDefault( e => e.Id == id);
    }

    public ICollection<Evento> GetEventos()
    {
        return _db.Eventos.OrderBy( e => e.Nombre).ToList();
    }

    public bool Save()
    {
        return _db.SaveChanges() >= 0 ? true : false;
    }

    public bool UpdateEvento(Evento evento)
    {
        _db.Eventos.Update(evento);
        return Save();
    }
}
