using InfoTrackAssignment.Data;
using InfoTrackAssignment.Interfaces;
using Microsoft.EntityFrameworkCore;
using Shared.Models;
using System.Text.RegularExpressions;

namespace InfoTrackAssignment.Services
{
    public class ScrapeService : IScrapeService
    {
        public HttpClient _httpClient;
        private IConfiguration _configuration;
        public MyContext _dbContext;

        public ScrapeService(HttpClient httpClient, IConfiguration configuration, MyContext dbContext)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
            _httpClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,*/*;q=0.8");
            _httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-GB,en;q=0.5");
            _configuration = configuration;
            _dbContext = dbContext;
        }

        public async Task<List<Solicitor>> GetScapedSolicitorsByCounty(string county, bool refresh)
        {
            try
            {
                if (!refresh)
                {
                    var dbSol = await _dbContext.Solicitors.Where(s => s.County.ToLower() == county.ToLower()).ToListAsync();

                    if (dbSol != null && dbSol.Any())
                    {
                        return dbSol;
                    }
                }

                //https://www.solicitors.com/conveyancing.html
                string baseURL = _configuration.GetValue<string>("SolicitorsBaseURL");

                var response = await _httpClient.GetAsync(baseURL + $"conveyancing+{county.ToLower()}.html");

                var html = await response.Content.ReadAsStringAsync();

                //somewhat failsafe. During the scraping process i had cases that the html was malformed or request blocked.
                if (html is null || html.Length < 10)
                {
                    return default;
                }

                var solicitorHtmlItems = Regex.Matches(html, @"<div class=""result-item"">(.*?)(?=<div class=""result-item""|<div class=""banner-block""|$)", RegexOptions.Singleline);

                List<Solicitor> solicitors = new List<Solicitor>();

                foreach (Match htmlItem in solicitorHtmlItems)
                {
                    var content = htmlItem.Value;

                    var name = Regex.Match(content, @"<span class=""h2"">(.*?)(?:<div|<span class=""rev)", RegexOptions.Singleline).Groups[1].Value.Trim();

                    var phone = Regex.Match(content, @"href=""tel:([^""]+)""").Groups[1].Value.Trim();

                    var address = Regex.Match(content, @"<address>(.*?)</address>", RegexOptions.Singleline).Groups[1].Value.Trim();

                    var description = Regex.Match(content, @"</a>\s*<p>(.*?)</p>", RegexOptions.Singleline).Groups[1].Value.Trim();

                    var website = Regex.Match(content, @"<a target=""_blank"" href=""([^""]+)"" rel=""nofollow""").Groups[1].Value.Trim();

                    var profile = Regex.Match(content, @"href=""(/[^""]+\.html)"" class=""link-map""").Groups[1].Value.Trim();

                    var logo = Regex.Match(content, @"<img src=""(/logos/[^""]+)""").Groups[1].Value.Trim();

                    //ratings section
                    var ratingBlock = Regex.Match(content, @"<span class=""rev-results"">(.*?)</span>", RegexOptions.Singleline).Value;

                    //count stars for the rating
                    var fullStars = Regex.Matches(ratingBlock, @"star-full").Count;
                    var halfStars = Regex.Matches(ratingBlock, @"star-half").Count;
                    var rating = fullStars + (halfStars * 0.5);

                    //get the count from the parenthesis
                    var reviewCount = Regex.Match(ratingBlock, @"\((\d+)\)").Groups[1].Value;

                    if (reviewCount != null && !reviewCount.Equals("0") && fullStars == 0 && halfStars == 0)
                    {
                        rating = 9999;//using 9999 to indicate no rating, 0 can be a valid rating
                    }

                    Solicitor solicitor = new Solicitor
                    {
                        Name = name,
                        Address = address,
                        Phone = phone,
                        Summary = description,
                        Website = website,
                        Rating = rating == 9999 ? "No rating" : $"{rating}/5",
                        RatingCounts = reviewCount,
                        Logo = logo,
                        County = county
                    };

                    solicitors.Add(solicitor);
                }

                //could also delete also existing ones in case of updated information
                //_dbContext.Solicitors.RemoveRange(_dbContext.Solicitors);

                //can also use the logic of the newly added solicitors to fufill this requiremnt: "can you detect and alert on new solicitors appearing in the results?" jus running out fo time.
                var dbSolicitorPhonesByCounty = _dbContext.Solicitors
                    .AsNoTracking()
                    .Where(s => s.County.ToLower() == county.ToLower())
                    .Select(s => s.Phone)
                    .ToList();

                var solsToSave = solicitors
                    .Where(s => !dbSolicitorPhonesByCounty.Contains(s.Phone))
                    .ToList();

                await _dbContext.Solicitors.AddRangeAsync(solicitors);
                await _dbContext.SaveChangesAsync();

                return solicitors;
            }
            catch
            {
                throw;
            }
        }
    }
}