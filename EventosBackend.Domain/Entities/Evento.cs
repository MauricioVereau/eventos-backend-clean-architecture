using System.ComponentModel.DataAnnotations;

namespace EventosBackend.Domain.Entities;

public class Evento
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; } = default!;

    [Required]
    public string Descripcion { get; set; } = default!;

    [Required]
    public DateTime FechaInicio { get; set; }

    [Required]
    public DateTime FechaFin { get; set; }

    [Required]
    public string Lugar { get; set; } = default!;

    [Required]
    public string Ciudad { get; set; } = default!;

    [Required]
    public decimal PrecioEntrada { get; set; }

    public int AforoMaximo { get; set; }
    public bool EsActivo { get; set; } = true;
}
