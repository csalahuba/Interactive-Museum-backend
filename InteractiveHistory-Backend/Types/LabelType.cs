using Microsoft.EntityFrameworkCore;


[Owned]
public class LabelType
{
    public required string Label { get; set; }
    public required double Weight { get; set; }
}