public class QuestionaireDto
{
    public int Id { get; set; }
    public required int Museum { get; set; }
    public required List<MultiLanguage> Question { get; set; }
    public required List<LabelType> Labels { get; set; }
}