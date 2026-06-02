using MeetMind.Application.Interfaces;
using MeetMind.Infrastructure.Persistence;
using MeetMind.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MeetMind.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IMeetingService, MeetingService>();
        services.AddHttpClient<IAiAnalysisService, GeminiAnalysisService>();

        return services;
    }
}