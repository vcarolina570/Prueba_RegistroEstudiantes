using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RegsitroEstudiantes.Domain.Enums;  

namespace RegsitroEstudiantes.Application.Common
{
    public class LoginResponse
    {
        public int IdCuenta { get; set; }
        public string Username { get; set; }
        public string Nombre { get; set; }
        public string AccessToken { get; init; }
        public string RefreshToken { get; init; }
        public DateTime AccessTokenExpires { get; init; }
        public DateTime RefreshTokenExpires { get; init; }
        public string TipoCuenta { get; init; }
        public string UserNombre { get; init; }
        public string CuentaEmail { get; init; }
        public string EstadoCuenta { get; init; }
    }
}
