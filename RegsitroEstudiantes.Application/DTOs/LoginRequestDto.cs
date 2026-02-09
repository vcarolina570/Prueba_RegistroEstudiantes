using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Application.DTOs
{
    public class LoginRequestDto
    {
        public string LoginIdentifier { get; set; }
        public string Password { get; set; }
    }
}
