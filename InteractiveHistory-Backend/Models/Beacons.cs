public class Beacons
{
    public required int Id { get; set; }

    public required int Major { get; set; }

    public required int Minor { get; set; }

    public required string Label { get; set; }

    public Artifacts? Artifact { get; set; }
}