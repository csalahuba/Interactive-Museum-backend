using System.ComponentModel.DataAnnotations;

public class MuseumsDto
{
    public int Id { get; set; }

    public required List<MultiLanguage> MuseumName { get; set; }

    public required List<MultiLanguage> MuseumDescription { get; set; }

    public List<string>? MuseumImages { get; set; }

    public required List<FloorOfRooms> RoomNumbers { get; set; }

    public required int NrOfFloors { get; set; }

    public required double Latitude { get; set; }

    public required double Longitude { get; set; }

    public required List<string> FloorPlan { get; set; }

    [Range(0, double.MaxValue)]
    public required double FloorPlanWidth { get; set; }

    [Range(0, double.MaxValue)]
    public required double FloorPlanHeight { get; set; }

    [Range(0, double.MaxValue)]
    public required double FloorPlanWidthSvg { get; set; }

    [Range(0, double.MaxValue)]
    public required double FloorPlanHeightSvg { get; set; }

    public required double FloorPlanRotation { get; set; }

    public required bool isInteractive { get; set; }
}