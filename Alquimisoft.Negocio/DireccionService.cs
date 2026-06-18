using AlquimiaSoft.Datos.Repositories;
using AlquimiaSoft.Modelo;
using AlquimiaSoft.Modelo.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alquimisoft.Negocio
{
    public class DireccionService : IDireccionService
    {
        private readonly IDireccionRepository _direccionRepository;
        private readonly IClienteRepository _clienteRepository;

        public DireccionService(IDireccionRepository direccionRepository, IClienteRepository clienteRepository)
        {
            _direccionRepository = direccionRepository;
            _clienteRepository = clienteRepository;
        }

        public async Task<DireccionResponseDto> CreateAsync(int clienteId, CrearDireccionDto dto)
        {
            var cliente = await _clienteRepository.GetByIdAsync(clienteId);
            if (cliente == null)
                throw new Exception("cliente no encontrado");

            if (dto.EsMatriz)
            {
                var existeMatriz= await _direccionRepository.ExisteMatrizAsync(clienteId);
                if (existeMatriz)
                {
                    throw new Exception("el cliente ya tiene direccion matriz");
                }
            }
            var direccion = new Direccion
            {
                Provincia = dto.Provincia,
                Ciudad = dto.Ciudad,
                DireccionTexto = dto.DireccionTexto,
                EsMatriz = dto.EsMatriz,
                ClienteId = clienteId
            };

            var DireccionGuardada = await _direccionRepository.CreateAsync(direccion);
            return new DireccionResponseDto
            {
                Id=DireccionGuardada.Id,
                Provincia=DireccionGuardada.Provincia,
                Ciudad=DireccionGuardada.Ciudad,
                DireccionTexto=DireccionGuardada.DireccionTexto,
                EsMatriz=DireccionGuardada.EsMatriz
            };
        }
    

        
        

        public async Task<List<DireccionResponseDto>> GetByClienteAsync(int clienteId)
        {
            var cliente = await _clienteRepository.GetByIdAsync(clienteId);
            if(cliente == null)
            {
                throw new Exception("cliente no encontrado");
            }

            var direcciones=await _direccionRepository.GetByClienteIdAsync(clienteId);
            return direcciones.Select(d => new DireccionResponseDto { Id = d.Id, 
            Provincia=d.Provincia,Ciudad=d.Ciudad,DireccionTexto=d.DireccionTexto,EsMatriz=d.EsMatriz}).ToList();
        }
    }
}
