using AboutMeWeb.Data;
using AboutMeWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace AboutMeWeb.Services
{
    public class BioService : IBioService
    {
        private readonly ApplicationDbContext _context;
        public BioService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<BioEntry>> GetAllAsync()
        {
            return await _context.BioEntries
                .AsNoTracking()
                .OrderBy(b => b.Year)
                .ThenBy(b => b.Id)
                .ToListAsync();
        }
        public async Task<BioEntry?> GetByIdAsync(int id)
        {
            return await _context.BioEntries
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        public async Task CreateAsync(BioEntry entry)
        {
            _context.BioEntries.Add(entry);

            await _context.SaveChangesAsync();
        }
        public async Task<bool> UpdateAsync(BioEntry entry)
        {
            var existing = await _context.BioEntries.FindAsync(entry.Id);

            if (existing == null)
            {
                return false;
            }

            existing.Year = entry.Year;
            existing.Title = entry.Title;
            existing.Text = entry.Text;
            existing.Image = entry.Image;

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entry = await _context.BioEntries.FindAsync(id);

            if (entry == null)
            {
                return false;
            }

            _context.BioEntries.Remove(entry);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
