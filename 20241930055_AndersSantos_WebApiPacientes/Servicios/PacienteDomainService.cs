using _20241930055_AndersSantos_WebApiPacientes.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _20241930055_AndersSantos_WebApiPacientes.Servicios
{
    public class PacienteDomainService
    {
        public void Validar(Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
                throw new Exception("El nombre completo no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(paciente.NumeroIdentidad)
                || paciente.NumeroIdentidad.Length != 13)
                throw new Exception("La identidad debe tener 13 caracteres sin guiones.");

            if (string.IsNullOrWhiteSpace(paciente.Telefono)
                || paciente.Telefono.Length < 8)
                throw new Exception("El teléfono debe tener al menos 8 dígitos.");

            if (paciente.FechaNacimiento > DateTime.Now)
                throw new Exception("La fecha no puede ser mayor a la actual.");
        }
    }
}