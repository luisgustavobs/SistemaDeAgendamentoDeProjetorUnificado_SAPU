using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SAPU.Appliacation.Interfaces;
using SAPU.Domain.Interfaces;
using SAPU.Infra.Data;
using SAPU.Infra.Data.Repositories;
using SAPU.Infra.Integracoes;

namespace SAPU.Infra;

public static class DepedencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SAPUDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IProjetorRepository, ProjetorRepository>();
        services.AddScoped<IProfessorRepository, ProfessorRepository>();
        services.AddScoped<IRegistroRepository, RegistroRepository>();
        services.AddScoped<IPerifericoRepository, PerifericoRepository>();
        services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
        services.AddHttpClient<IInstituicaoClient, InstituicaoClient>(client => client.BaseAddress = new Uri(configuration["Instituicao:BaseUrl"]!));

        return services;
    }
}