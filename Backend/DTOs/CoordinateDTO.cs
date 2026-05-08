using System.Globalization;

public class Coordinate
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public static bool TryParse(string value, out Coordinate? result)
    {
        result = null;

        var parts = value.Split(',');
        if (parts.Length != 2
            || !double.TryParse(parts[0], CultureInfo.InvariantCulture, out var lat)
            || !double.TryParse(parts[1], CultureInfo.InvariantCulture, out var lng))
        {
            return false;
        }

        result = new Coordinate { Latitude = lat, Longitude = lng };
        return true;
    }
}