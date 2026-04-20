using Autofac;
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
using DustInTheWind.RequestR.Extensions.Autofac;

namespace DustInTheWind.UrlDump;

internal static class DependenciesSetup
{
    public static void ConfigureContainer(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterType<JobRepository>().As<IJobRepository>().InstancePerLifetimeScope();
        containerBuilder.RegisterType<Log>().As<ILog>().InstancePerLifetimeScope();
        containerBuilder.RegisterType<Web>().As<IWeb>().InstancePerLifetimeScope();
        containerBuilder.RegisterType<DumpDisplay>().As<IDumpDisplay>().InstancePerLifetimeScope();
        containerBuilder.RegisterType<FileSystem>().As<IFileSystem>().InstancePerLifetimeScope();

        containerBuilder.RegisterType<RetrieveFilesCommand>().AsSelf();

        containerBuilder.RegisterUseCaseEngine(options => options.AddFromAssemblyContaining<RetrieveRequest>());
    }
}