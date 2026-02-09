using RegsitroEstudiantes.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Domain.Entities
{
    public class ErrorsLogs : Entity
    {
        public string? Action { get; set; }
        public string? Detalle { get; set; }
        public string? Error { get; set; }
    }
}
