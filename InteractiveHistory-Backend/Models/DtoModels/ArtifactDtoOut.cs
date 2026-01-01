public class ArtifactsDtoOut
{
    public int Id { get; set; }

    public required int Floor { get; set; }

    public required int Room { get; set; }

    public required List<MultiLanguage> ArtifactName { get; set; }

    public required List<MultiLanguage> ShortArtifactDescription { get; set; }

    public required List<MultiLanguage> ArtifactDescription { get; set; }

    public required List<string> ArtifactImages { get; set; }

    public required List<LabelType> Labels { get; set; }

    public int? MuseumId { get; set; }

    public int? CoordinateX { get; set; }

    public int? CoordinateY { get; set; }
}