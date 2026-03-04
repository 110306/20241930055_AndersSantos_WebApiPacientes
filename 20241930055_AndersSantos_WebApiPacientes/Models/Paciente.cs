using System;
using System.Collections.Generic;
using System.Text;

namespace _20241930055_AndersSantos_WebApiPacientes.Models
{
    public class Paciente
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string NumeroIdentidad { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public bool Activo { get; set; }
    }
}