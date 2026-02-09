using MediatR;

namespace RegsitroEstudiantes.Application.Features
{
	public class CreateEnrollmentCommand : IRequest
	{
		public int AuthenticatedAccountId { get; set; }
		public List<int> CourseIds { get; set; }
	}
}