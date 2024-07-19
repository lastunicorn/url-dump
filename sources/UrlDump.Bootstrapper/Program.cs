// URL Dump
// Copyright (C) 2014-2024 Dust in the Wind
// 
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <http://www.gnu.org/licenses/>.

using Autofac;
using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando.Setup.Autofac;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.UrlDump.Adapters.LogAccess;
using DustInTheWind.UrlDump.Application.Retrieve;
using DustInTheWind.UrlDump.DataAccess;
using DustInTheWind.UrlDump.Ports.DataAccess;
using DustInTheWind.UrlDump.Ports.LogAccess;
using DustInTheWind.UrlDump.Ports.WebAccess;
using DustInTheWind.UrlDump.Presentation;
using DustInTheWind.UrlDump.WebAccess;
using MediatR.Extensions.Autofac.DependencyInjection;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;

namespace DustInTheWind.UrlDump.Bootstrapper;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        try
        {
            ApplicationHeader applicationHeader = new();
            applicationHeader.Display();

            ConsoleTools.Commando.Application application = ApplicationBuilder.Create()
                .ConfigureServices(containerBuilder =>
                {
                    containerBuilder.RegisterType<JobRepository>().As<IJobRepository>();
                    containerBuilder.RegisterType<LogFile>().As<ILogFile>();
                    containerBuilder.RegisterType<WebFileProvider>().As<IWebFileProvider>();

                    containerBuilder.RegisterType<RetrieveFilesCommand>().AsSelf();

                    MediatRConfiguration mediatRConfiguration = MediatRConfigurationBuilder.Create(typeof(RetrieveRequest).Assembly)
                        .WithAllOpenGenericHandlerTypesRegistered()
                        .Build();
                    containerBuilder.RegisterMediatR(mediatRConfiguration);
                })
                .RegisterCommandsFrom(typeof(RetrieveFilesCommand).Assembly)
                .Build();

            await application.RunAsync(args);

            CustomConsole.WriteLine();
            CustomConsole.WriteLineSuccess("All Done!");
        }
        catch (Exception ex)
        {
            CustomConsole.WriteError(ex);
        }
    }
}