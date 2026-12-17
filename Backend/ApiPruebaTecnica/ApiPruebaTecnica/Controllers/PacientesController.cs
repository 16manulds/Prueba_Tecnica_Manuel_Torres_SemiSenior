using ApiPruebaTecnica.Modelos;
using ApiPruebaTecnica.Repositorios.IRepositorios;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ApiPruebaTecnica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteRepositorio _pacienteRepositorio;

        public PacientesController(IPacienteRepositorio pacienteRepositorio)
        {
            _pacienteRepositorio = pacienteRepositorio;
        }


        [HttpGet]
        [Route("listarPacientes")]
        public async Task<IActionResult> ListarPacientes()
        {
            var pacientes = await _pacienteRepositorio.ListarPacientesAsync();
            return Ok(pacientes);
        }

        
        [HttpPost]
        [Route("crearPaciente")]
        public async Task<IActionResult> CrearPaciente([FromBody] Paciente paciente)
        {
            var resultado = await _pacienteRepositorio.CrearPacienteAsync(paciente);
            if (resultado <= 0)
            {
                return BadRequest("Error al crear el paciente.");
            }
            return Ok("Paciente creado exitosamente.");
        }
                
    }
}
