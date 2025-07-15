public class BeaconsDtoIn
{
    public required int Id { get; set; }

    public required int Minor { get; set; }

    public required int Major { get; set; }

    public required string Label { get; set; }
    
    public int? ArtifactId { get; set; }
}