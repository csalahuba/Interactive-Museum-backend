public class Artifacts
{
    public int Id { get; set; }

    public required int Floor { get; set; }

    public required int Room { get; set; }

    public required List<MultiLanguage> ArtifactName { get; set; }

    public required List<MultiLanguage> ArtifactDescription { get; set; }

    public required List<string> ArtifactImages { get; set; }

    public required List<LabelType> Labels { get; set; }
    public Museums? Museum { get; set; }

    public double? CoordinateX { get; set; }

    public double? CoordinateY { get; set; }
}