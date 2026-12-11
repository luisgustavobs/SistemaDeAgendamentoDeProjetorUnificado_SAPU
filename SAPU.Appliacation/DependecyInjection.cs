using Microsoft.Extensions.DependencyInjection;
using SAPU.Appliacation.Interfaces;
using SAPU.Appliacation.Services;

namespace SAPU.Appliacation;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProfessorService, ProfessorService>();
        services.AddScoped<IProjetorService, ProjetorService>();
        services.AddScoped<IAgendamentoService, AgendamentoService>();
        services.AddScoped<IRegistroService, RegistroService>();
        services.AddScoped<IPerifericoService, PerifericoService>();

        return services;
    }
}