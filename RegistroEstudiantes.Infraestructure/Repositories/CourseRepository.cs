using Microsoft.EntityFrameworkCore;
using RegsitroEstudiantes.Application.Contracts.Persistence;
using RegsitroEstudiantes.Domain.Entities;
using RegsitroEstudiantes.Infraestructure.Persistence;

namespace RegsitroEstudiantes.Infraestructure.Repositories
{
	public class CourseRepository : ICourseRepository
	{
		private readonly AppDbContext _context;

		public CourseRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<Course> GetByIdAsync(int id)
		{
			var response = await _context.Courses.FindAsync(id);
			return response;
		}

		public async Task<IEnumerable<Course>> GetAllAsync()
		{
			var response = await _context.Courses
				.Where(c => c.IsActive)
				.Include(c => c.instructor)
				.ToListAsync();

			return response;
		}
	}
}