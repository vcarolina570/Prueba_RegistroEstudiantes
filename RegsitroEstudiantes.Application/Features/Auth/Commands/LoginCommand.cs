using MediatR;
using RegsitroEstudiantes.Application.DTOs;

namespace RegsitroEstudiantes.Application.Features.Auth.Commands;

public class LoginCommand : IRequest<LoginResponseDto>
{
	public string LoginIdentifier { get; set; }
	public string Password { get; set; }
}