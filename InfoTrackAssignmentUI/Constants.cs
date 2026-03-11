namespace InfoTrackAssignmentUI
{
    public class Constants
    {
        public const string ApiBaseUrl = "https://localhost:5001/";
        public const string ScrapeSiteBaseUrl = "https://www.solicitors.com";
        public const string SolicitorsEndpoint = "api/Scrape/GetSolicitorsScrapeByCounty?county={0}&refresh={1}";
        public static readonly string[] Countries = [ "London", "Birmingham", "Leeds", "Manchester", "Sheffield", "Bradford", "Liverpool", "Bristol" ];
    }
}