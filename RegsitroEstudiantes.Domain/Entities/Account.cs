using RegsitroEstudiantes.Domain.Entities.Common;
using RegsitroEstudiantes.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RegsitroEstudiantes.Domain.Entities
{
  
    public class Account : Entity
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public byte[] PasswordHash { get; set; } = null!;
        public byte[] PasswordSalt { get; set; } = null!;
        public int IdReferencia { get; set; } = 0!;
        public EnumAccountType TipoCuenta { get; set; }
        public int IdEstado { get; set; }
    }
}
