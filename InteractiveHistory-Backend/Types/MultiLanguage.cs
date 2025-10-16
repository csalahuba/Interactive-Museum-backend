using Microsoft.EntityFrameworkCore;

[Owned]
public class MultiLanguage
{
    public required string Lang { get; set; }
    public required string Text { get; set; }
}

[Owned]
public class Label
{
    public required List<MultiLanguage> Texts { get; set; }
}