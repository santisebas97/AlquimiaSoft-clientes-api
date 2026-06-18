using AlquimiaSoft.Modelo;
using AlquimiaSoft.Modelo.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alquimisoft.Negocio
{
    public interface IDireccionService
    {
        Task<List<DireccionResponseDto>> GetByClienteAsync(int clienteId);//recibe el id del cliente y devuelve las direcciones
        Task<DireccionResponseDto> CreateAsync(int clienteId, CrearDireccionDto dto);//recibe el ide del cliente y revisa si tiene matriz
    }
}
