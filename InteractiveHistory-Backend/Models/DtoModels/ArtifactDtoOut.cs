public class ArtifactsDtoOut
{
    public int Id { get; set; }

    public required int Floor { get; set; }

    public required int Room { get; set; }

    public required string ArtifactName { get; set; }

    public required string ArtifactDescription { get; set; }

    public required List<byte[]> ArtifactImages { get; set; }

    public required List<string> Labels { get; set; }

    public required MuseumsDtoOut Museum { get; set; }

    public BeaconsDtoOut? Beacon { get; set; }

    public required string Language { get; set; }
}