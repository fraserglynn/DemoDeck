namespace DemoDeck.Helpers
{
    public static class IdHelper
    {
        public static string Create()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 8);
        }
    }
}
