using MediatR;

namespace RegsitroEstudiantes.Application.Features.Auth.Commands;

public class RegisterCommand : IRequest<int>
{
	public string FirstName { get; set; }
	public string LastName { get; set; }
	public string Email { get; set; }
	public string Password { get; set; }
}