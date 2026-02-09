using RegsitroEstudiantes.Application.Contracts.Persistence;
using RegsitroEstudiantes.Infraestructure.Persistence;

namespace RegsitroEstudiantes.Infraestructure.Repositories
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly AppDbContext _db;
		private IStudentRepository _studentRepository;
		private ICourseRepository _courseRepository;
		private IInstructorRepository _instructorRepository;
		private IEnrollmentRepository _enrollmentRepository;
		private IRefreshTokenRepository _refreshTokenercurity;
		private IAccountRepository _accountRepository;

		public UnitOfWork(AppDbContext db)
		{
			_db = db;
		}

		public IStudentRepository StudentRepository => _studentRepository ??= new StudentRepository(_db);
		public ICourseRepository CourseRepository => _courseRepository ??= new CourseRepository(_db);
		public IInstructorRepository InstructorRepository => _instructorRepository ??= new InstructorRepository(_db);
		public IEnrollmentRepository EnrollmentRepository => _enrollmentRepository ??= new EnrollmentRepository(_db);
		public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenercurity ??= new RefreshTokenRepository(_db);
		public IAccountRepository AccountRepository => _accountRepository ??= new AccountRepository(_db);

		public async Task<int> SaveChangesAsync()
		{
			return await _db.SaveChangesAsync();
		}
		public void Dispose()
		{
			_db.Dispose();
		}
	}
}