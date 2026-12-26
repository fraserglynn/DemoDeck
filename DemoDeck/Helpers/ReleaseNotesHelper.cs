using System.Text.RegularExpressions;

namespace DemoDeck.Helpers
{
    public static class ReleaseNotesHelper
    {
        private static readonly Regex _link = new Regex(@"\[([^\]]+)\]\([^)]+\)");
        private static readonly Regex _escapedCharacter = new Regex(@"\\([\\`*_{}\[\]()#+\-.!<>&])");
        private static readonly Regex _extraBlankLines = new Regex(@"\n{3,}");

        public static string ToPlainText(string? markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
            {
                return string.Empty;
            }

            IEnumerable<string> lines = markdown.Replace("\r\n", "\n").Split('\n').Select(ToPlainLine);
            return _extraBlankLines.Replace(string.Join("\n", lines), "\n\n").Trim();
        }

        private static string ToPlainLine(string markdown)
        {
            string line = markdown.Trim();
            if (line.StartsWith('#'))
            {
                line = line.TrimStart('#').Trim();
            }
            else if (line.StartsWith("- ") || line.StartsWith("* "))
            {
                line = "•  " + line.Substring(2).Trim();
            }

            line = line.Replace("**", string.Empty);
            line = _link.Replace(line, "$1");
            return _escapedCharacter.Replace(line, "$1");
        }
    }
}
