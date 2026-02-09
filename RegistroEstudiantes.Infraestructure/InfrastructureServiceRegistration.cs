using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RegsitroEstudiantes.Application.Contracts.Persistence;
using RegsitroEstudiantes.Infraestructure.Persistence;
using RegsitroEstudiantes.Infraestructure.Repositories;
using RegsitroEstudiantes.Infrastructure.Services;

namespace RegsitroEstudiantes.Infrastructure;

public static class InfrastructureServiceRegistration
{
	public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<AppDbContext>(options =>
			options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

		services.AddScoped<IUnitOfWork, UnitOfWork>();
		services.AddScoped<ISecurityService, SecurityService>();

		return services;
	}
}