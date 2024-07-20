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

using Newtonsoft.Json;

namespace DustInTheWind.UrlDump.Adapters.DataAccess;

internal class JJob
{
    [JsonProperty]
    public string UrlTemplate { get; set; }

    [JsonProperty]
    public string DestinationDirectory { get; set; }

    [JsonProperty]
    public int StartIndex { get; set; }

    [JsonProperty]
    public int EndIndex { get; set; }

    [JsonProperty]
    public int MinSleep { get; set; }

    [JsonProperty]
    public int MaxSleep { get; set; }
}