using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Modelo.DTOs
{
    public class CrearDireccionDto
    {
        public required string Provincia { get; set; }
        public required string Ciudad { get; set; }
        public required string DireccionTexto { get; set; }
        public bool EsMatriz {  get; set; }

    }
}
