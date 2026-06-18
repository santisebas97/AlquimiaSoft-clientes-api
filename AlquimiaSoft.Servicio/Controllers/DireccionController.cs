using AlquimiaSoft.Modelo.DTOs;
using Alquimisoft.Negocio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AlquimiaSoft.Servicio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DireccionController : ControllerBase
    {
        private readonly IDireccionService _direccionService;

        public DireccionController(IDireccionService direccionService)
        {
            _direccionService = direccionService;
        }

        [HttpGet("{clienteId}")]
        public async Task<IActionResult> ObtenerDirecciones(int clienteId)
        {
            try
            {
                var direcciones = await _direccionService.GetByClienteAsync(clienteId);
                return Ok(direcciones);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("{clienteId}")]
        public async Task<IActionResult> AgregarDireccion(int clienteId, [FromBody] CrearDireccionDto dto)
        {
            try
            {
                var resultado = await _direccionService.CreateAsync(clienteId, dto);
                return Ok(resultado);
            }
            catch (Exception ex) { 
            return BadRequest(ex.Message);
            }
        }
    }
}
