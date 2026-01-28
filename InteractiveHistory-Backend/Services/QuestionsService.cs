using System.Reflection.Metadata;
using Microsoft.EntityFrameworkCore;

public class QuestionsService : IQuestionsService
{
    public readonly IQuestionsRepository _repository;
    public readonly ILogger<QuestionsService> _logger;

    public QuestionsService(IQuestionsRepository questionsRepository, ILogger<QuestionsService> logger)
    {
        _repository = questionsRepository;
        _logger = logger;
    }

    private List<QuestionaireDto> parseToQuestionsDto(List<Questions> questions)
    {
        var questionsDto = new List<QuestionaireDto>();

        foreach (var question in questions)
        {
            questionsDto.Add(new QuestionaireDto
            {
                Id = question.Id,
                Museum = question.Museum.Id,
                Question = question.Question,
                Labels = question.Labels
            });
        }

        return questionsDto;
    }

    public async Task<List<QuestionaireDto>> GetQuestions(int? id, int? museumId, string? question, string? label)
    {
        var repo = _repository.GetQuestions().AsQueryable();

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any question!");
        }

        if (id != null)
        {
            repo = repo.Where(q => q.Id == id);
        }

        if (museumId != null)
        {
            repo = repo.Where(q => q.Museum.Id == museumId);
        }

        if (!string.IsNullOrEmpty(question))
        {
            repo = repo.Where(q => q.Question.Any(q => q.Text.ToLower().Contains(question.ToLower())));
        }

        if (!string.IsNullOrEmpty(label))
        {
            repo = repo.Where(q => q.Labels.Any(l => l.Label == label));
        }

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any questions!");
        }

        return await repo.Select(q => new QuestionaireDto
        {
            Id = q.Id,
            Museum = q.Museum.Id,
            Question = q.Question,
            Labels = q.Labels
        }).AsNoTracking().ToListAsync();
    }

    public async Task<List<QuestionaireDto>> AddQuestions(List<QuestionaireDto> questions)
    {
        var questionsToAdd = new List<Questions>();
        var wrongQuestions = "";

        foreach (var question in questions)
        {
            if (question == null)
            {
                _logger.LogWarning($"Can\'t add empty question!");
                wrongQuestions += $"Can\'t add empty question!\n";
                continue;
            }

            if (_repository.GetQuestions().Any(b => b.Id == question.Id && b.Museum.Id == question.Museum))
            {
                _logger.LogWarning($"Question with {question.Id} id allreadry exists in this museum!");
                wrongQuestions += $"Question with {question.Id} id allreadry exists in this museum!\n";
                continue;
            }

            var museum = _repository.GetMuseums().Where(m => m.Id == question.Museum).First();

            if (museum == null)
            {
                _logger.LogWarning($"Musem with {question.Museum} id can't be found!");
                wrongQuestions += $"Musem with {question.Museum} id can't be found!\n";
                continue;
            }

            questionsToAdd.Add(new Questions
            {
                Id = question.Id,
                Museum = museum,
                Question = question.Question,
                Labels = question.Labels
            });
        }

        if (questionsToAdd == null || !questionsToAdd.Any())
        {
            throw new ArgumentException("Can\'t add any question!");
        }

        try
        {
            await _repository.AddQuestions(questionsToAdd);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the questions!");
            throw new InvalidOperationException("Couldn\'t save the questions!");
        }

        if (wrongQuestions != "")
        {
            throw new Exception(wrongQuestions);
        }

        return parseToQuestionsDto(questionsToAdd);
    }

    public async Task<List<QuestionaireDto>> UpdateQuestions(List<QuestionaireDto> questions)
    {
        var questionsToUpdate = new List<Questions>();
        var wrongQuestions = "";

        foreach (var question in questions)
        {
            if (question == null)
            {
                _logger.LogWarning($"Can\'t update empty question!");
                wrongQuestions += $"Can\'t update empty question!\n";
                continue;
            }

            var questionFromDatabase = _repository.GetQuestions().Include(m => m.Museum).FirstOrDefault(q => q.Id == question.Id && q.Museum.Id == question.Museum);

            if (questionFromDatabase == null)
            {
                _logger.LogWarning($"Question {question.Id} id doesn\'t exists!");
                wrongQuestions += $"Question {question.Id} id doesn\'t exists!\n";
                continue;
            }

            questionsToUpdate.Add(new Questions
            {
                Id = questionFromDatabase.Id,
                Museum = questionFromDatabase.Museum,
                Question = question.Question ?? new List<MultiLanguage>(),
                Labels = question.Labels ?? new List<LabelType>()
            });
        }

        if (questionsToUpdate == null || !questionsToUpdate.Any())
        {
            throw new ArgumentException("Can\'t update any question!");
        }

        try
        {
            await _repository.UpdateQuestions(questionsToUpdate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the questions!");
            throw new InvalidOperationException("Couldn\'t save the questions!");
        }

        if (wrongQuestions != "")
        {
            throw new Exception(wrongQuestions);
        }

        return parseToQuestionsDto(questionsToUpdate);
    }

    public async Task DeleteQuestions(List<int> questionIds)
    {
        var questionsToDelete = new List<Questions>();
        var wrongQuestions = "";

        foreach (var questionId in questionIds)
        {
            var questionsFromDatabase = _repository.GetQuestions().FirstOrDefault(q => q.Id == questionId);

            if (questionsFromDatabase == null)
            {
                _logger.LogWarning($"Question with {questionId} can\'t be found ");
                wrongQuestions += $"Question with {questionId} can\'t be found\n";
                continue;
            }

            questionsToDelete.Add(questionsFromDatabase);

            if (questionsToDelete == null || !questionsToDelete.Any())
            {
                throw new ArgumentException("Can\'t delete any question!");
            }
        }

        try
        {
            await _repository.DeleteQuestions(questionsToDelete);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the questions!");
            throw new InvalidOperationException("Couldn\'t save the questions!");
        }

        if (wrongQuestions != "")
        {
            throw new Exception(wrongQuestions);
        }
    }
}