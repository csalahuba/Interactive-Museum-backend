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
        foreach (var question in questions)
        {
            _context.Questions.Add(question);
        }
        await _context.SaveChangesAsync();
    }

    public async Task UpdateQuestions(List<Questions> questions)
    {
        foreach (var question in questions)
        {
            var existing = await _context.Questions
                .Include(q => q.Question)
                .Include(q => q.Labels)
                .Include(q => q.Museum)
                .FirstOrDefaultAsync(q => q.Id == question.Id);

            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(question);

                existing.Question.Clear();
                if (question.Question != null)
                {
                    foreach (var ques in question.Question)
                        existing.Question.Add(ques);
                }

                existing.Labels.Clear();
                if (question.Labels != null)
                {
                    foreach (var lbl in question.Labels)
                        existing.Labels.Add(lbl);
                }
            }
        }
        await _context.SaveChangesAsync();
    }

    public async Task DeleteQuestions(List<Questions> questions)
    {
        foreach (var question in questions)
        {
            _context.Questions.Remove(question);
        }
        await _context.SaveChangesAsync();
    }
}