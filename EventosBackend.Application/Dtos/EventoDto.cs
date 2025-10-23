using System.ComponentModel.DataAnnotations;

namespace EventosBackend.Application.Dtos;

public class EventoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = default!;
    public string Descripcion { get; set; } = default!;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public string Lugar { get; set; } = default!;
    public string Ciudad { get; set; } = default!;
    public decimal PrecioEntrada { get; set; }
    public int AforoMaximo { get; set; }
    public bool EsActivo { get; set; } = true;

    // Propiedades de conveniencia para listados
    public string FechaRango => FechaInicio.Date == FechaFin.Date
        ? FechaInicio.ToString("dd/MM/yyyy")
        : $"{FechaInicio:dd/MM/yyyy} - {FechaFin:dd/MM/yyyy}";

    public string EstadoTexto => EsActivo ? "Activo" : "Inactivo";
}
