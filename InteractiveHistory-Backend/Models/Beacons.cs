using System.Diagnostics.CodeAnalysis;
using System.Globalization;

public class Beacons
{
    public int Id { get; set; }

    public required Museums Museum { get; set; }

    public required string UUID { get; set; }

    public required int Major { get; set; }

    public required int Minor { get; set; }

    public int? TxPower { get; set; }

    public int? PowerFromOneMeter { get; set; }

    public required string Label { get; set; }

    public required double CoordinateX { get; set; }

    public required double CoordinateY { get; set; }
}