using MediatR;
using RegsitroEstudiantes.Application.DTOs;

namespace RegsitroEstudiantes.Application.Features.Auth.Commands
{
	public class RefreshTokenCommand : IRequest<LoginResponseDto>
	{
		public string AccessToken { get; set; }
		public string RefreshToken { get; set; }
	}
}