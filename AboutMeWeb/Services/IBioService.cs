using AboutMeWeb.Models;

namespace AboutMeWeb.Services
{
    public interface IBioService
    {
        Task<List<BioEntry>> GetAllAsync();
        Task<BioEntry?> GetByIdAsync(int id);
        Task CreateAsync(BioEntry entry);
        Task<bool> UpdateAsync(BioEntry entry);
        Task<bool> DeleteAsync(int id);
    }
}
