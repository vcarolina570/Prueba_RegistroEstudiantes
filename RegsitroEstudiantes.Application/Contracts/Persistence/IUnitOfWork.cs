using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Application.Contracts.Persistence
{
    public interface IUnitOfWork
    {
        IStudentRepository StudentRepository { get; }
        ICourseRepository CourseRepository { get; }
        IInstructorRepository InstructorRepository { get; }
        IEnrollmentRepository EnrollmentRepository { get; }
        IRefreshTokenRepository RefreshTokenRepository { get; }
        IAccountRepository AccountRepository { get; }
        Task<int> SaveChangesAsync();
    }
}
