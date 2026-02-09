using RegsitroEstudiantes.Application.Contracts.Persistence;
using RegsitroEstudiantes.Domain.Entities;
using RegsitroEstudiantes.Infraestructure.Persistence;

namespace RegsitroEstudiantes.Infraestructure.Repositories
{
	public class InstructorRepository : IInstructorRepository
    {
		private readonly AppDbContext _context;

		public InstructorRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<Instructor> GetByIdAsync(int id)
		{
			var response = await _context.instructors.FindAsync(id);
			return response;
		}
	}
}