using Museum;
using Microsoft.EntityFrameworkCore;

public class QuestionsRepository : IQuestionsRepository
{
    private readonly MuseumContext _context;

    public QuestionsRepository(MuseumContext context)
    {
        _context = context;
    }

    public IQueryable<Museums> GetMuseums()
    {
        return _context.Museums;
    }

    public IQueryable<Questions> GetQuestions()
    {
        return _context.Questions;
    }

    public async Task AddQuestions(List<Questions> questions)
    {
        _context.Questions.AddRange(questions);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateQuestions(List<Questions> questions)
    {
        _context.Questions.UpdateRange(questions);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteQuestions(List<Questions> questions)
    {
        _context.Questions.RemoveRange(questions);
        await _context.SaveChangesAsync();
    }
}