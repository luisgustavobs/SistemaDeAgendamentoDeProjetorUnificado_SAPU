using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SAPU.Domain.Interfaces;
using SAPU.Infra.Data;
using SAPU.Infra.Data.Repositories;

namespace SAPU.Infra;

public static class DepedencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SAPUDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("DefaultConnection")));

        // Repositórios
        services.AddScoped<IProfessorRepository, ProfessorRepository>();

        return services;
    }
}