using Sportovni.Liga.Api.Entities;

namespace Sportovni.Liga.Api.Repositories
{
    public class InMemoryTeamRepository : ITeamRepository
    {
        private readonly List<Team> _teams = new List<Team>
        {
            new Team {Id = 0, Name = "Florbal Hradec Králové"},
            new Team {Id = 1, Name = "FBC Dobruška"},
            new Team {Id = 2, Name = "FbK Kostelc nad Orlicí"}
        };

        public Task<List<Team>> GetAllAsync()
        {
            return Task.FromResult(_teams.ToList());
        }

        public Task<Team?> GetByIdAsync(int id)
        {
            foreach (var t in _teams)
            {
                if (t.Id == id)
                {
                    return Task.FromResult(t);
                }
            }
            return null;
        }
    }
}
