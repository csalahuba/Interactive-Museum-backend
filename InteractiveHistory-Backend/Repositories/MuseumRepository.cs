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
        return _context.Museums
            .Include(m => m.MuseumName)
            .Include(m => m.MuseumDescription)
            .Include(m => m.RoomNumbers)
            .Include(m => m.Beacons);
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
                .Include(m => m.RoomNumbers)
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

                existing.FloorPlan.Clear();
                if (museum.FloorPlan != null)
                {
                    foreach (var fp in museum.FloorPlan)
                        existing.FloorPlan.Add(fp);
                }

                existing.RoomNumbers.Clear();
                if (museum.RoomNumbers != null)
                {
                    foreach (var room in museum.RoomNumbers)
                        existing.RoomNumbers.Add(room);
                }
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteMuseums(List<Museums> museums, List<Beacons> beacons, List<Questions> questions)
    {
        foreach (var beacon in beacons)
        {
            _context.Beacons.Remove(beacon);
        }

        foreach (var question in questions)
        {
            _context.Questions.Remove(question);
        }

        foreach (var museum in museums)
        {
            _context.Museums.Remove(museum);
        }

        await _context.SaveChangesAsync();
    }
}