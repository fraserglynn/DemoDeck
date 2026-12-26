using System.Reflection;

namespace DemoDeck.Helpers
{
    public static class VersionHelper
    {
        public static string GetCurrent()
        {
            AssemblyInformationalVersionAttribute? attribute = typeof(VersionHelper).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
            return attribute == null ? string.Empty : attribute.InformationalVersion.Split('+')[0];
        }

        public static Version? Parse(string text)
        {
            if (Version.TryParse(text.TrimStart('v'), out Version? version) == false)
            {
                return null;
            }
            return new Version(version.Major, version.Minor, Math.Max(version.Build, 0));
        }
    }
}
