public class Museums
{
    public int Id { get; set; }

    public required List<MultiLanguage> MuseumName { get; set; }

    public required List<MultiLanguage> MuseumDescription { get; set; }

    public List<string>? MuseumImages { get; set; }

    public required List<int> RoomNumbers { get; set; } //A tomb hossza az emeletek szama, igy nem kell kulon custom valtozo

    public required double Latitude { get; set; }

    public required double Longitude { get; set; }

    public required List<Artifacts> Artifacts { get; set; }

    public required List<Beacons> Beacons { get; set; }
}