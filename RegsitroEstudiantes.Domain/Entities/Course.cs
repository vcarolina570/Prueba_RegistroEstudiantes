using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RegsitroEstudiantes.Domain.Entities.Common;


namespace RegsitroEstudiantes.Domain.Entities
{
    public class Course : Entity
    {
        public string Name { get; set; }
        public int Credits { get; set; }
        public int InstructorId { get; set; }
        public Instructor instructor { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
