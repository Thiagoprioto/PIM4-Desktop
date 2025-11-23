using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM4_Desktop.DTO
{
    public class ChamadoDTO
    {
        public int IdChamado { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Prioridade { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }
        public int IdStatus { get; set; }
        public int IdUsuarioSolicitante { get; set; }
        public int? IdTecnicoResponsavel { get; set; }
    }
}
