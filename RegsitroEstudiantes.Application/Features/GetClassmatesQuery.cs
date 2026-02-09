using MediatR;
using RegsitroEstudiantes.Application.DTOs;

namespace RegsitroEstudiantes.Application.Features
{
	public class GetClassmatesQuery : IRequest<IEnumerable<StudentDto>>
	{
		public int AuthenticatedAccountId { get; set; }
	}
}
