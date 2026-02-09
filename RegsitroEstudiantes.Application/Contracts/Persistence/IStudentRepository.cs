using RegsitroEstudiantes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Application.Contracts.Persistence
{
    public interface IStudentRepository
    {
        Task<Student> GetByIdAsync(int id);
        Task<Student> GetByEmailAsync(string email);
        Task<IEnumerable<Student>> GetAllAsync();
        Task AddAsync(Student student);
        Task<IEnumerable<Student>> GetByIdsAsync(List<int> ids);
    }
}
