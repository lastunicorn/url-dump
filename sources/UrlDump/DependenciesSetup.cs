using Microsoft.Extensions.DependencyInjection;
using DustInTheWind.UrlDump.Adapters.DataAccess;
using DustInTheWind.UrlDump.Adapters.FileSystemAccess;
using DustInTheWind.UrlDump.Adapters.LogAccess;
using DustInTheWind.UrlDump.Adapters.UserAccess;
using DustInTheWind.UrlDump.Adapters.WebAccess;
using DustInTheWind.UrlDump.Application.Retrieve;
using DustInTheWind.UrlDump.Ports.DataAccess;
using DustInTheWind.UrlDump.Ports.FileSystemAccess;
using DustInTheWind.UrlDump.Ports.LogAccess;
using DustInTheWind.UrlDump.Ports.UserAccess;
using DustInTheWind.UrlDump.Ports.WebAccess;
using DustInTheWind.UrlDump.Presentation;
using DustInTheWind.RequestR.Extensions.Microsoft.DependencyInjection;

namespace DustInTheWind.UrlDump;

internal static class DependenciesSetup
{
    public static void ConfigureContainer(IServiceCollection services)
    {
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<ILog, Log>();
        services.AddScoped<IWeb, Web>();
        services.AddScoped<IDumpDisplay, DumpDisplay>();
        services.AddScoped<IFileSystem, FileSystem>();

        services.AddTransient<RetrieveFilesCommand>();

        services.AddUseCaseEngine(options => options.AddFromAssemblyContaining<RetrieveRequest>());
    }
}