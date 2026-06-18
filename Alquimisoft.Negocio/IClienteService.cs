using AlquimiaSoft.Modelo;
using AlquimiaSoft.Modelo.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alquimisoft.Negocio
{
    public interface IClienteService
    {
        
        Task<List<ClienteResponseDto>> GetAllAsync();//el negocio recibe data del repositorio y lo pasa al controller
        Task<List<ClienteResponseDto>> SearchAsync(string parametro);//recibe el parametro, llama al repo y devuelve la data
        Task<ClienteResponseDto> CreateAsync(CrearClienteDto dto);//validar que no haya dos clientes con el mismo # de identificacion y que sea matriz
        Task<ClienteResponseDto> UpdateAsync(int id, ActualizarClienteDto dto);//que no haya duplicados con mismo numero de identificacion
        Task DeleteAsync(int id);   //borrar direcciones

    }
}
