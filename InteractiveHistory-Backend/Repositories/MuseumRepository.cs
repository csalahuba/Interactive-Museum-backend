using Museum;
using Microsoft.EntityFrameworkCore;

public class MuseumRepository : IMuseumRepository
{
    private readonly MuseumContext _context;

    public MuseumRepository(MuseumContext context)
    {
        _context = context;
    }

    public IQueryable<Museums> GetMuseums()
    {
        return _context.Museums;
    }

    public IQueryable<Beacons> GetBeacons()
    {
        return _context.Beacons;
    }

    public IQueryable<Artifacts> GetArtifacts()
    {
        return _context.Artifacts;
    }

    public IQueryable<Questions> GetQuestions()
    {
        return _context.Questions;
    }

    public async Task AddMuseums(List<Museums> museums)
    {
        foreach (var museum in museums)
        {
            _context.Museums.Add(museum);
        }
        await _context.SaveChangesAsync();
    }

    public async Task UpdateMuseums(List<Museums> museums)
    {
        foreach (var museum in museums)
        {
            var existing = await _context.Museums
                .Include(m => m.MuseumName)
                .Include(m => m.MuseumDescription)
                .FirstOrDefaultAsync(m => m.Id == museum.Id);

            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(museum);

                existing.MuseumName.Clear();
                if (museum.MuseumName != null)
                {
                    foreach (var name in museum.MuseumName)
                        existing.MuseumName.Add(name);
                }

                existing.MuseumDescription.Clear();
                if (museum.MuseumDescription != null)
                {
                    foreach (var desc in museum.MuseumDescription)
                        existing.MuseumDescription.Add(desc);
                }

                existing.RoomNumbers = museum.RoomNumbers?.ToList() ?? new List<FloorOfRooms>();
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteMuseums(List<Museums> museums, List<Beacons> beacons, List<Questions> questions)
    {
        if (beacons.Any() && beacons != null)
        {
            foreach (var beacon in beacons)
            {
                _context.Beacons.Remove(beacon);
            }
        }

        if (questions.Any() && questions != null)
        {
            foreach (var question in questions)
            {
                _context.Questions.Remove(question);
            }
        }

        await _context.SaveChangesAsync();
    }
}