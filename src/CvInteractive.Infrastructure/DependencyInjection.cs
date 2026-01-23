using CvInteractive.Core.Interfaces;
using CvInteractive.Core.Services;
using CvInteractive.Core.Tools;
using CvInteractive.Infrastructure.Data;
using CvInteractive.Infrastructure.FileStorage;
using CvInteractive.Infrastructure.LlmProviders;
using CvInteractive.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CvInteractive.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, string storagePath)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ISlugRepository, SlugRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IDemoRepository, DemoRepository>();
        services.AddScoped<IAdminConfigRepository, AdminConfigRepository>();

        services.AddSingleton<IFileStorageService>(new LocalFileStorageService(storagePath));

        services.AddSingleton<IContextManager, ContextManager>();

        services.AddScoped<ILlmTool, NavigateDemoTool>();
        services.AddScoped<ILlmTool, GetDemoStateTool>();
        services.AddScoped<ILlmTool, QueryProjectDocsTool>();
        services.AddScoped<ILlmTool, QueryDemoDocsTool>();
        services.AddScoped<ILlmTool, ListProjectsTool>();
        services.AddScoped<ILlmTool, SelectProjectTool>();

        services.AddScoped<ILlmProviderAdapter, ConfigurableLlmProviderAdapter>();

        services.AddScoped<ILlmService>(sp =>
        {
            var provider = sp.GetRequiredService<ILlmProviderAdapter>();
            var contextManager = sp.GetRequiredService<IContextManager>();
            var tools = sp.GetServices<ILlmTool>();
            return new LlmService(provider, contextManager, tools);
        });

        return services;
    }
}
