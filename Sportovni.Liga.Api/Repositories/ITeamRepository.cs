using Sportovni.Liga.Api.Entities;

namespace Sportovni.Liga.Api.Repositories
{
    public interface ITeamRepository
    {
        Task<List<Team>> GetAllAsync();
        Task<Team?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<Team> AddAsync(Team team);
        Task<Team?> UpdateAsync(int id, Team team);
    }
}
