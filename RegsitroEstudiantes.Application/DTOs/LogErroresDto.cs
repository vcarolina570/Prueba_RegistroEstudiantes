using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Application.DTOs
{
    public class LogErroresDto
    {
        public int Id { get; set; }
        public int IdPuntoVenta { get; set; }
        public string? Action { get; set; }
        public string? Detalle { get; set; }
        public string? Error { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
