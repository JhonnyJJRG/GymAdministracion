using System;
using System.Collections.Generic;

namespace GymAdministracion.Models;

public partial class Entrenadores
{
    public int EntrenadorId { get; set; }

    public int UserId { get; set; }

    public string? Especialidad { get; set; }

    public string? Certificaciones { get; set; }

    public DateOnly FechaIngreso { get; set; }

    public bool IsActive { get; set; }
}
