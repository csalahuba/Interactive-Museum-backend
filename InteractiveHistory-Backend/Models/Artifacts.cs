public class Artifacts
{
    public int Id { get; set; }

    public required int Floor { get; set; }

    public required int Room { get; set; }

    public required Dictionary<string, string> ArtifactName { get; set; }

    public required Dictionary<string, string> ArtifactDescription { get; set; }

    public required List<byte[]> ArtifactImages { get; set; }

    public required List<Dictionary<string, string>> Labels { get; set; }

    public Museums? Museum { get; set; }

    public Beacons? Beacon { get; set; } 
}