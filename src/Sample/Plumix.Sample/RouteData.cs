using System;
using System.Collections.Generic;

// Dart parity source (reference): dart_sample/lib/sample_routes.dart (exact sample parity)

namespace Plumix;

public sealed class RouteData
{
    public RouteData(string name, IReadOnlyDictionary<string, string>? queryParameters = null, object? arguments = null)
    {
        Name = name;
        QueryParameters = queryParameters ?? new Dictionary<string, string>();
        Arguments = arguments;
    }

    public string Name { get; }

    public IReadOnlyDictionary<string, string> QueryParameters { get; }

    public object? Arguments { get; }

    public string Location
    {
        get
        {
            if (QueryParameters.Count == 0)
            {
                return Name;
            }

            var pairs = new List<string>();
            foreach ((string key, string value) in QueryParameters)
            {
                pairs.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value)}");
            }

            return $"{Name}?{string.Join('&', pairs)}";
        }
    }

    public static RouteData FromLocation(string location, object? arguments = null)
    {
        string[] parts = location.Split('?', 2);
        var queryParameters = new Dictionary<string, string>();
        foreach (string pair in parts.Length > 1 ? parts[1].Split('&', StringSplitOptions.RemoveEmptyEntries) : [])
        {
            string[] entry = pair.Split('=', 2);
            queryParameters[Uri.UnescapeDataString(entry[0])] =
                entry.Length > 1 ? Uri.UnescapeDataString(entry[1]) : string.Empty;
        }

        return new RouteData(parts[0].Length == 0 ? SampleRoutes.Menu : parts[0], queryParameters, arguments);
    }
}
