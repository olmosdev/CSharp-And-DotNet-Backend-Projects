using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository
{
    // To inject this new layer called "Repository", go to Program.cs
    public class BeerRepository : IRepository<Beer>
    {
        private StoreContext _context;

        public BeerRepository(StoreContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Beer>> Get()
            => await _context.Beers.ToListAsync();

        public async Task<Beer> GetById(int id)
            => await _context.Beers.FindAsync(id);

        public async Task Add(Beer beer)
            => await _context.Beers.AddAsync(beer);

        // Entity Framework does not have an Update method in async mode
        public void Update(Beer beer)
        {
            _context.Beers.Attach(beer);
            _context.Beers.Entry(beer).State = EntityState.Modified;
        }

        // Entity Framework does not have an Delete method in async mode too
        public void Delete(Beer beer)
            => _context.Beers.Remove(beer);

        public async Task Save()
            => await _context.SaveChangesAsync();

        public IEnumerable<Beer> Search(Func<Beer, bool> filter)
            => _context.Beers.Where(filter).ToList();
    }
}
