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
using MediatR.Extensions.Autofac.DependencyInjection;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;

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

        MediatRConfiguration mediatRConfiguration = MediatRConfigurationBuilder.Create(typeof(RetrieveRequest).Assembly)
            .WithAllOpenGenericHandlerTypesRegistered()
            .Build();

        containerBuilder.RegisterMediatR(mediatRConfiguration);
    }
}