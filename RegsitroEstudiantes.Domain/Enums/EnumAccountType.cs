using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Domain.Enums
{
    public enum EnumAccountType
    {
        [Description("Administrador")]
        Administrador = 1,
        [Description("Instructor")]
        Instructor = 2,
        [Description("Estudiante")]
        Estudiante = 3

    }
}
