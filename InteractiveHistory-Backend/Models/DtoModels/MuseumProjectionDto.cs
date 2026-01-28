public class MuseumProjectionDto
{
    public int Id { get; set; }

    public string? MuseumImages { get; set; }

    public required List<FloorOfRooms> RoomNumbers { get; set; }

    public required double Latitude { get; set; }

    public required double Longitude { get; set; }

    public required double FloorPlanRotation { get; set; }
}