using AlquimiaSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Datos.Repositories
{
    public interface IDireccionRepository
    {
        Task<List<Direccion>> GetByClienteIdAsync(int clienteId);//devuelve las direcciones de un cliente por su id
        Task<Direccion> CreateAsync(Direccion direccion);//recibe una direccion y devuelve la direccion con id(matriz o direccion adicional)
        Task<bool> ExisteMatrizAsync(int clienteId);//revisar si un cliente tiene matriz true si ya tiene
    }
}
