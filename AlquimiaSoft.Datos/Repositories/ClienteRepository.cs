using AlquimiaSoft.Modelo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Datos.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AlquimiasoftContext _context;
        public ClienteRepository(AlquimiasoftContext context)
        {
            _context = context;
        }

        public async Task<Cliente> CreateAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente); //añado el cliente en memoria
            await _context.SaveChangesAsync(); //lo guardo en la base
            return cliente; //retorno el cliente con el id generado
        }

        public async Task DeleteAsync(int id)
        {
            var cliente= await _context.Clientes.FindAsync(id);//encuentro al cliente por el id
            if (cliente != null) {
            _context.Clientes.Remove(cliente); // si encuentra el id borra el cliente
                await _context.SaveChangesAsync();
            }

        }

        public async Task<bool> ExistePorIdentificacionAsync(string numeroIdentificacion, int? id = null)
        {
            return await _context.Clientes.AnyAsync(c => c.NumeroIdentificacion == numeroIdentificacion
                                                    && c.Id != id); //regresa true o false si encuentra o no un cliente con el numero de identificacion
        }

        public async Task<List<Cliente>> GetAllAsync()
        {
            return await _context.Clientes.Include(c=>c.Direcciones).ToListAsync();//el include trae la dirreciones de la tabla direcciones del cliente
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _context.Clientes.Include(c => c.Direcciones).FirstOrDefaultAsync(c => c.Id == id);//encuentra el cliente por id o devuelve null
        }

        public async Task<List<Cliente>> SearchAsync(string parametro)
        {
            return await _context.Clientes.Include(c=>c.Direcciones).Where(c=>c.Nombres.Contains(parametro)||c.NumeroIdentificacion.Contains(parametro)).ToListAsync();//obtiene clientes que tengan ese nombre o ese numero
        }

        public async Task<Cliente> UpdateAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente); //actualiza el cliente
            await _context.SaveChangesAsync();
            return cliente;
        }
    }
}
