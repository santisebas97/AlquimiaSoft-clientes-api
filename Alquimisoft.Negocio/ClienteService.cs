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
    public class ClienteService : IClienteService
    {

        private readonly IClienteRepository _clienteRepository;
        //private readonly IDireccionRepository _direccionRepository;

        public ClienteService(IClienteRepository clienteRepository)//, IDireccionRepository direccionRepository)
        {
            _clienteRepository = clienteRepository;
            //_direccionRepository = direccionRepository;
        }

        public async Task<ClienteResponseDto> CreateAsync(CrearClienteDto dto)
        {
            var existe= await _clienteRepository.ExistePorIdentificacionAsync(dto.NumeroIdentificacion);
            if (existe)
            {
                throw new Exception("Ya existe un cliente con ese número de identificación");
            }

            var cliente = new Cliente
            {
                TipoIdentificacion = dto.TipoIdentificacion,
                NumeroIdentificacion = dto.NumeroIdentificacion,
                Nombres = dto.Nombres,
                Email = dto.Email,
                Celular = dto.Celular,
                Direcciones = new List<Direccion>
                {
                    new Direccion
                    {
                        Provincia=dto.DireccionMatriz.Provincia,
                        Ciudad=dto.DireccionMatriz.Ciudad,
                        DireccionTexto=dto.DireccionMatriz.DireccionTexto,
                        EsMatriz=true
                    }
                }
            };

            var ClienteNuevo= await _clienteRepository.CreateAsync(cliente);
            return MapToResponseDto(ClienteNuevo);
            
        }

        private ClienteResponseDto MapToResponseDto(Cliente cliente)
        {
            var matriz = cliente.Direcciones?.FirstOrDefault(d => d.EsMatriz);
            return new ClienteResponseDto
            {
                Id = cliente.Id,
                TipoIdentificacion = cliente.TipoIdentificacion,
                NumeroIdentificacion = cliente.NumeroIdentificacion,
                Nombres = cliente.Nombres,
                Email = cliente.Email,
                Celular = cliente.Celular,
                Provincia = matriz?.Provincia ?? "",
                Ciudad = matriz?.Ciudad ?? "",
                DireccionTexto = matriz?.DireccionTexto ?? ""
            };
        }

        public async Task DeleteAsync(int id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);
            if (cliente == null)
            {
                throw new Exception($"cliente no encontrado");
            }
            await _clienteRepository.DeleteAsync(id);
        }

        public async Task<List<ClienteResponseDto>> GetAllAsync()
        {
            var clientes=await _clienteRepository.GetAllAsync();
            return clientes.Select(c=>MapToResponseDto(c)).ToList();
        }

        public async Task<List<ClienteResponseDto>> SearchAsync(string parametro)
        {
            var clientes=await _clienteRepository.SearchAsync(parametro);
            return clientes.Select(c => MapToResponseDto(c)).ToList();
        }

        public async Task<ClienteResponseDto> UpdateAsync(int id, ActualizarClienteDto dto)
        {
            var clienteExistente = await _clienteRepository.GetByIdAsync(id);
            if (clienteExistente == null)
            {
                throw new Exception("Cliente no encontrado");
            }

            var existe = await _clienteRepository.ExistePorIdentificacionAsync(dto.NumeroIdentificacion, id);
            if (existe)
            {
                throw new Exception("ya existe un cliente con esa identificación");
            }

            clienteExistente.TipoIdentificacion = dto.TipoIdentificacion;
            clienteExistente.NumeroIdentificacion = dto.NumeroIdentificacion;
            clienteExistente.Nombres = dto.Nombres;
            clienteExistente.Email = dto.Email;
            clienteExistente.Celular = dto.Celular;
            var clienteActualizado= await _clienteRepository.UpdateAsync(clienteExistente);

            return MapToResponseDto(clienteActualizado);
        }

       
    }
}
