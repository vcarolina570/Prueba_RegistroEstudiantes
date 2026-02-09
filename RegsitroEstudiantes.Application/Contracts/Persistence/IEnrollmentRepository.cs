using RegsitroEstudiantes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Application.Contracts.Persistence
{
    public interface IEnrollmentRepository
    {
        Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseIdAsync(int courseId);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentIdAsync(int studentId);
        Task AddAsync(Enrollment enrollment);
        Task AddRangeAsync(IEnumerable<Enrollment> enrollments);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseIdsAsync(List<int> courseIds);
    }
}
