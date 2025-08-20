public class MuseumsDtoIn
{
    public int Id { get; set; }

    public required List<MultiLanguage> MuseumName { get; set; }

    public required List<MultiLanguage> MuseumDescription { get; set; }

    public List<string>? MuseumImages { get; set; }

    public required List<int> RoomNumbers { get; set; }

    public required double Latitude { get; set; }

    public required double Longitude { get; set; }

    public List<ArtifactsDtoOut>? Artifacts { get; set; }

    public List<BeaconDto>? Beacons { get; set; }

    public required string FloorPlan { get; set; }

    public required double FloorPlanWidth { get; set; }

    public required double FloorPlanHeight { get; set; }

    public required double FloorPlanWidthSvg { get; set; }

    public required double FloorPlanHeightSvg { get; set; }
}