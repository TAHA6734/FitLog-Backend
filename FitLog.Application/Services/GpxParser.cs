using FitLog.Application.DTOs.Workout;
using Microsoft.AspNetCore.Http;
using System.Globalization;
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
            var eleElement = point.Element(ns + "ele");

            double? elevation = null;
            if (eleElement != null &&
                double.TryParse(eleElement.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var ele))
            {
                elevation = ele;
            }

            if (latAttr != null && lonAttr != null &&
            double.TryParse(latAttr.Value, System.Globalization.CultureInfo.InvariantCulture, out var lat) &&
            double.TryParse(lonAttr.Value, System.Globalization.CultureInfo.InvariantCulture, out var lon))
            {
                coordinates.Add(new CoordinateDto { Lat = lat, Lng = lon, Elevation = elevation });
            }
        }

        return coordinates;
    }

    public static double CalculateElevationGain(List<CoordinateDto> coordinates)
    {
        if (coordinates == null || coordinates.Count < 2)
            return 0;

        const double noiseThresholdMeters = 1.0;
        double gain = 0;

        for (int i = 1; i < coordinates.Count; i++)
        {
            var prev = coordinates[i - 1].Elevation;
            var curr = coordinates[i].Elevation;

            if (prev.HasValue && curr.HasValue)
            {
                var diff = curr.Value - prev.Value;
                if (diff > noiseThresholdMeters)
                {
                    gain += diff;
                }
            }
        }

        return Math.Round(gain, 1);
    }
}