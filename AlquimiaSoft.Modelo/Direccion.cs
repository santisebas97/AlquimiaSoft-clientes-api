using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Modelo
{
    public class Direccion
    {
        public int Id { get; set; }
        public required string Provincia { get; set; }
        public required string Ciudad { get; set; }
        public required string DireccionTexto { get; set; }
        public bool EsMatriz { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
    }
}
