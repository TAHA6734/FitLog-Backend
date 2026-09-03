using FitLog.Application.DTOs.Workout;
using Microsoft.AspNetCore.Http;
using System.Xml.Linq;

namespace FitLog.Application.Services;

public static class GpxParser
{
    public static async Task<List<CoordinateDto>> ParseAsync(IFormFile gpxFile)
    {
        var coordinates = new List<CoordinateDto>();

        using var stream = gpxFile.OpenReadStream();
        var doc = await XDocument.LoadAsync(stream, LoadOptions.None, CancellationToken.None);

        XNamespace ns = doc.Root?.Name.Namespace ?? XNamespace.None;

        var trackPoints = doc.Descendants(ns + "trkpt");

        foreach (var point in trackPoints)
        {
            var latAttr = point.Attribute("lat");
            var lonAttr = point.Attribute("lon");

            if (latAttr != null && lonAttr != null &&
            double.TryParse(latAttr.Value, System.Globalization.CultureInfo.InvariantCulture, out var lat) &&
            double.TryParse(lonAttr.Value, System.Globalization.CultureInfo.InvariantCulture, out var lon))
            {
                coordinates.Add(new CoordinateDto { Lat = lat, Lng = lon });
            }
        }

        return coordinates;
    }
}
