using _20241930055_AndersSantos_WebApiPacientes.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _20241930055_AndersSantos_WebApiPacientes.Servicios
{
    public class PacienteAppService
    {
        private readonly List<Paciente> _pacientes;
        private readonly PacienteDomainService _domainService;

        public PacienteAppService(PacienteDomainService domainService)
        {
            _domainService = domainService;

            _pacientes = new List<Paciente>
            {
                new Paciente { Id = 1, NombreCompleto = "Ashley Machado", NumeroIdentidad = "0301200500011", FechaNacimiento = new DateTime(2005,4,6), Telefono = "99993333", Activo = true },
                new Paciente { Id = 2, NombreCompleto = "Sasha Suazo",    NumeroIdentidad = "1201200600022", FechaNacimiento = new DateTime(2006,9,25), Telefono = "88884444", Activo = true },
                new Paciente { Id = 3, NombreCompleto = "Lurvin Romero",  NumeroIdentidad = "0301200420033", FechaNacimiento = new DateTime(2004,10,31), Telefono = "77772222", Activo = true }
            };
        }

        public List<Paciente> ObtenerTodos()
        {
            return _pacientes;
        }

        public Paciente ObtenerPorId(int id)
        {
            return _pacientes.FirstOrDefault(p => p.Id == id);
        }

        public void Agregar(Paciente paciente)
        {
            _domainService.Validar(paciente);
            paciente.Id = _pacientes.Max(p => p.Id) + 1;
            _pacientes.Add(paciente);
        }

        public void Actualizar(int id, Paciente pacienteActualizado)
        {
            var paciente = ObtenerPorId(id);
            if (paciente == null)
                throw new Exception("Paciente no encontrado.");

            _domainService.Validar(pacienteActualizado);

            paciente.NombreCompleto = pacienteActualizado.NombreCompleto;
            paciente.NumeroIdentidad = pacienteActualizado.NumeroIdentidad;
            paciente.FechaNacimiento = pacienteActualizado.FechaNacimiento;
            paciente.Telefono = pacienteActualizado.Telefono;
            paciente.Activo = pacienteActualizado.Activo;
        }

        public void Eliminar(int id)
        {
            var paciente = ObtenerPorId(id);
            if (paciente == null)
                throw new Exception("Paciente no encontrado.");

            _pacientes.Remove(paciente);
        }
    }
}