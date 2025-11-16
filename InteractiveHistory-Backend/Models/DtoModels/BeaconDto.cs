public class BeaconDto
{
    public int Id { get; set; }

    public required int Museum { get; set; }

    public required string UUID { get; set; }

    public required uint Minor { get; set; }

    public required uint Major { get; set; }

    public required string Label { get; set; }

    public required double CoordinateX { get; set; }

    public required double CoordinateY { get; set; }

    public required double RoomNr { get; set; }

}