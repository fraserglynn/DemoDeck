using System.IO;
using System.Reflection;

namespace DemoDeck.Helpers
{
    public static class StarterDeckHelper
    {
        private const string Prefix = "StarterDeck/";

        private static readonly Assembly _assembly = typeof(StarterDeckHelper).Assembly;

        public static List<string> GetFiles()
        {
            return _assembly.GetManifestResourceNames().Where(n => n.StartsWith(Prefix)).Select(n => n.Substring(Prefix.Length)).ToList();
        }

        public static byte[] Read(string file)
        {
            using (Stream stream = _assembly.GetManifestResourceStream(Prefix + file) ?? throw new FileNotFoundException(null, file))
            using (MemoryStream content = new MemoryStream())
            {
                stream.CopyTo(content);
                return content.ToArray();
            }
        }
    }
}
