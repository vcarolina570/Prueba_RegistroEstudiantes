using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Domain.Exceptions
{
    public class EnrollmentRuleException:Exception
    {
        public EnrollmentRuleException(string message) : base(message)
        {
        }
    }
}
