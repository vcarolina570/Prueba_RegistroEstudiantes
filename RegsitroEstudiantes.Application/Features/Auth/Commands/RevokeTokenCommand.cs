using MediatR;
using RegsitroEstudiantes.Application.DTOs;

namespace RegsitroEstudiantes.Application.Features.Auth.Commands
{
	public class RevokeTokenCommand : IRequest
	{
		public int AccountId { get; set; }
	}
}