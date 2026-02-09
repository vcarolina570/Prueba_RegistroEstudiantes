using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RegsitroEstudiantes.Domain.Enums;

namespace RegsitroEstudiantes.Application.DTOs
{
    public class AuthResponseDto
    {
        public string AccessToken { get; init; }
        public DateTime AccessTokenExpires { get; init; }
        public string RefreshToken { get; init; }
        public DateTime RefreshTokenExpires { get; init; }
        public string TipoCliente { get; init; }
        public string Username { get; init; }
        public EnumAccountStatement EstadoCuenta { get; init; }
        public int IdCuenta { get; init; }
        public string? CuentaEmail { get; set; }
        public string? LoginIdentifier { get; set; }
        public string? Password { get; set; }
    }
}
