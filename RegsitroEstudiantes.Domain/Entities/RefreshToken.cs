using RegsitroEstudiantes.Domain.Entities.Common;
using RegsitroEstudiantes.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Domain.Entities
{
    public class RefreshToken : Entity
    {
        public string Token { get; set; }
        public DateTime Expires { get; set; }
        public DateTime? Revoked { get; set; }
        public bool IsRevoked { get; set; }
        public string? ReplacedByToken { get; set; }
        public int IdCuenta { get; set; }
        [ForeignKey("IdCuenta")]
        public Account Cuenta { get; set; }
        public EnumAccountType IdTipoCuenta { get; set; }
    }
}
