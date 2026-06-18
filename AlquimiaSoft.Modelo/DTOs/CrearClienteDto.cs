using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Modelo.DTOs
{
    public class CrearClienteDto
    {
        public required string TipoIdentificacion { get; set; }
        public required string NumeroIdentificacion { get; set; }
        public required string Nombres { get; set; }
        public required string Email { get; set; }
        public required string Celular { get; set; }
        public required CrearDireccionDto DireccionMatriz { get; set; }

    }
}
