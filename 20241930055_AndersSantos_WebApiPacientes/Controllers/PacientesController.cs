using _20241930055_AndersSantos_WebApiPacientes.Models;
using _20241930055_AndersSantos_WebApiPacientes.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using TuProyecto.Models;
using TuProyecto.Services;

namespace TuProyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly PacienteAppService _service;

        public PacientesController(PacienteAppService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var paciente = _service.ObtenerPorId(id);
            if (paciente == null)
                return NotFound();

            return Ok(paciente);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Paciente paciente)
        {
            _service.Agregar(paciente);
            return Created("", paciente);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Paciente paciente)
        {
            _service.Actualizar(id, paciente);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Eliminar(id);
            return Ok();
        }
    }
}