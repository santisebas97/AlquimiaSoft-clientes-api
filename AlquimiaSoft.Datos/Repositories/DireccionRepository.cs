using AlquimiaSoft.Modelo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Datos.Repositories
{
    public class DireccionRepository : IDireccionRepository
    {
        private readonly AlquimiasoftContext _context;

        public DireccionRepository (AlquimiasoftContext context)
        {
            _context = context;
        } 

        public async Task<Direccion> CreateAsync(Direccion direccion)
        {
            _context.Direcciones.Add(direccion);//agrega la direccion del cliente
            await _context.SaveChangesAsync();
            return direccion;//retorna la direccion con el id de la base
        }

        public async Task<bool> ExisteMatrizAsync(int clienteId)
        {
            return await _context.Direcciones.AnyAsync(d => d.ClienteId == clienteId && d.EsMatriz);//busca si hay direcciones y si son matriz
        }

        public async Task<List<Direccion>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Direcciones.Where(d => d.ClienteId == clienteId).ToListAsync();//devuelve las direcciones y matriz del cliente 
        }
    }
}
