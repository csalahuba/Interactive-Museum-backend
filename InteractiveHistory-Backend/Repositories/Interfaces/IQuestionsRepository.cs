public interface IQuestionsRepository
{
    IQueryable<Museums> GetMuseums();
    IQueryable<Questions> GetQuestions();
    Task AddQuestions(List<Questions> questions);
    Task UpdateQuestions(List<Questions> questions);
    Task DeleteQuestions(List<Questions> questions);
}