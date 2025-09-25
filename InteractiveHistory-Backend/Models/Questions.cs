public class Questions
{
    public int Id { get; set; }
    public required Museums Museum { get; set; }
    public required string Question { get; set; }
    public required List<LabelType> Labels { get; set; }
}