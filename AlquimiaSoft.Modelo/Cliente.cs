using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Modelo
{
    public class Cliente
    {
        public int Id { get; set; }
        public required string TipoIdentificacion { get; set; }
        public required string NumeroIdentificacion { get; set; }
        public required string Nombres { get; set; }
        public required string Email { get; set; }
        public required string Celular { get; set; }
        public ICollection<Direccion> Direcciones { get; set; }
    }
}
