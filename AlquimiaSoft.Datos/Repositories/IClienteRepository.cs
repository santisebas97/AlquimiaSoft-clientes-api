using AlquimiaSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Datos.Repositories
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> GetAllAsync(); // obtener la lista de los clientes 
        Task<List<Cliente>> SearchAsync(string nombre); // obtener cliente(s) por nombre o numero de identificacion
        Task<Cliente?>GetByIdAsync(int id); //obtener cliente por id
        Task<bool> ExistePorIdentificacionAsync(string numeroIdentificacion, int? id=null);// validar si ya existe el numero de identificacion al momento de crear un cliente o para editar el numero de identificacion de un cliente 
        Task<Cliente> CreateAsync(Cliente cliente); // crear un cliente
        Task<Cliente> UpdateAsync(Cliente cliente); //editar un cliente
        Task DeleteAsync(int id); // borrar un cliente 
    }
}
