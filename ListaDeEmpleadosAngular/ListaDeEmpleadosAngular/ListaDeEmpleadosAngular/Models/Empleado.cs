using System;
using System.Collections.Generic;

namespace ListaDeEmpleadosAngular.Models;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public string NumeroEmpleado { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? Telefono { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public string Sexo { get; set; } = null!;
}
