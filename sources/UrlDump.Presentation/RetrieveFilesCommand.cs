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

using DustInTheWind.ConsoleTools;
using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls.Spinners;
using DustInTheWind.UrlDump.Application.Retrieve;
using MediatR;
using DustInTheWind.ConsoleTools.Controls.Spinners.Templates;

namespace DustInTheWind.UrlDump.Presentation;

[AnonymousCommand]
public class RetrieveFilesCommand : IConsoleCommand
{
    private readonly IMediator mediator;

    [AnonymousParameter(Order = 1)]
    public string ConfigFileName { get; set; }

    public RetrieveFilesCommand(IMediator mediator)
    {
        this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    public async Task Execute()
    {
        Console.WriteLine(ConfigFileName);

        RetrieveRequest request = new()
        {
            ConfigFileName = ConfigFileName
        };

        await mediator.Send(request);
    }
}