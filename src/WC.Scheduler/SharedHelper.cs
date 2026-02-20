namespace WC.Scheduler
{
    internal static class SharedHelper
    {
        public static string NormalizeScope(string scope)
        {
            if (string.IsNullOrEmpty(scope))
                return "unknown";

            return scope
                .Replace("/", "_")
                .Replace(".", "_")
                .Replace(":", "_")
                .Replace("*", "_")
                .Replace("<", "_")
                .Replace(">", "_")
                .Replace("?", "_")
                .Replace("/", "_")
                .Replace("|", "_")
                .Replace(",", "_")
                .Replace("'", "_")
                .Replace(" ", "_");
        }
    }
}
