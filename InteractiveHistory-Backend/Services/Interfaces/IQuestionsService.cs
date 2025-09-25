using System.Reflection.Emit;

public interface IQuestionsService
{
    Task<List<QuestionaireDto>> GetQuestions(int? id, int? museumId, string? question, string? label);

    Task<List<QuestionaireDto>> AddQuestions(List<QuestionaireDto> questions);

    Task<List<QuestionaireDto>> UpdateQuestions(List<QuestionaireDto> questions);

    Task DeleteQuestions(List<int> questionIds);
}