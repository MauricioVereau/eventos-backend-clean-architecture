using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventosBackend.Application.Dtos;

public class CreateEventoDto : IValidatableObject
{
    [Required]
    [StringLength(200)]
    public string Nombre { get; set; } = default!;

    [Required]
    [StringLength(1000)]
    public string Descripcion { get; set; } = default!;

    [Required]
    public DateTime FechaInicio { get; set; }

    [Required]
    public DateTime FechaFin { get; set; }

    [Required]
    [StringLength(200)]
    public string Lugar { get; set; } = default!;

    [Required]
    [StringLength(100)]
    public string Ciudad { get; set; } = default!;

    [Required]
    [Range(0, double.MaxValue)]
    public decimal PrecioEntrada { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int AforoMaximo { get; set; }

    // Opcional: permite al cliente indicar si el evento debe crearse como activo
    public bool EsActivo { get; set; } = true;

    // Validación personalizada: FechaFin no puede ser anterior a FechaInicio
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaFin < FechaInicio)
        {
            yield return new ValidationResult("La FechaFin debe ser mayor o igual a FechaInicio.", new[] { nameof(FechaFin), nameof(FechaInicio) });
        }
    }
}
