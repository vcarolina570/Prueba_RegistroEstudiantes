using RegsitroEstudiantes.Application.Contracts.Persistence;
using RegsitroEstudiantes.Domain.Entities;
using RegsitroEstudiantes.Infraestructure.Persistence;

namespace RegsitroEstudiantes.Infraestructure.Repositories
{
	public class ErrorsLogsRepository : IErrorsLogsRepository
    {
		private readonly AppDbContext _context;

		public ErrorsLogsRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<bool> InsertErrorAsync(ErrorsLogs objLogError)
		{
			//var response = await _context.AddAsync(objLogError);
			//return response;
			throw new NotImplementedException();
		}

		public bool InsertErrores(List<ErrorsLogs> listErrores)
		{
			throw new NotImplementedException();
		}

		bool IErrorsLogsRepository.InsertError(ErrorsLogs objLogError)
		{
			throw new NotImplementedException();
		}
	}
}