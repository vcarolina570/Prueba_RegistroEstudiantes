using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Application.DTOs
{
    public class EnrollmentRequestDto
    {
        public int StudentId { get; set; }
        public List<int> CourseIds { get; set; }
    }
}
