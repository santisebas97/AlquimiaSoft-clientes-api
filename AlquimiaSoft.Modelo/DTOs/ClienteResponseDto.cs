using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Modelo.DTOs
{
    public class ClienteResponseDto
    {
        public int Id { get; set; }
        public required string TipoIdentificacion { get; set; }
        public required string NumeroIdentificacion { get; set; }
        public required string Nombres { get; set; }
        public required string Email { get; set; }
        public required string Celular { get; set; }
        public required string Provincia { get; set; }
        public required string Ciudad { get; set; }
        public required string DireccionTexto { get; set; }
    }
}
