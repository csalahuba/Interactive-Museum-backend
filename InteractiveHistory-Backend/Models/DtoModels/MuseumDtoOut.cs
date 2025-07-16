public class MuseumsDtoOut
{
    public int Id { get; set; }

    public required string MuseumName { get; set; }

    public required string MuseumDescription { get; set; }

    public required List<byte[]> MuseumImages { get; set; }

    public required double Latitude { get; set; }

    public required double Longitude { get; set; }

    public required string Language { get; set; }
}