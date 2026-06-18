using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquimiaSoft.Modelo.DTOs
{
    public class DireccionResponseDto
    {
        public int Id {  get; set; }
        public string Provincia { get; set; }
        public string Ciudad { get; set; }
        public string DireccionTexto { get; set; }
        public bool EsMatriz { get; set; }
    }
}
