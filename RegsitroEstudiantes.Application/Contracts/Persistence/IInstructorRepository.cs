using RegsitroEstudiantes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Application.Contracts.Persistence
{
    public interface IInstructorRepository
    {
        Task<Instructor> GetByIdAsync(int id);
    }
}
