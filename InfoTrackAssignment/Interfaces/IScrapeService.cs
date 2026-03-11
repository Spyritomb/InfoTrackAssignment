using Shared.Models;

namespace InfoTrackAssignment.Interfaces
{
    public interface IScrapeService
    {
        Task<List<Solicitor>> GetScapedSolicitorsByCounty(string county, bool refresh);
    }
}