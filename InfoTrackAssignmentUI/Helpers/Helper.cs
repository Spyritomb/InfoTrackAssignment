using System.Text;

namespace InfoTrackAssignmentUI.Helpers
{
    public static class Helper
    {
        public static string GetGoogleMapsLink(this string address)
        {
            var encoded = Uri.EscapeDataString(address);
            return $"https://www.google.com/maps/search/?api=1&query={encoded}";
        }

        public static string SanitizeSolicitorName(this string name)
        {
            return name.Replace("</span>", "").Replace("<","").Replace("/>","").Replace(">","");
        }
    }
}
