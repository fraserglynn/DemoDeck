using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using System.IO;
using System.Text;

namespace DemoDeck.Services
{
    public class DeckFileService : IDeckFileService
    {
        private const string DeckFileName = "deck.json";
        private const string MediaFolder = "media";

        private readonly string _folder;

        public DeckFileService(string folder)
        {
            _folder = Path.GetFullPath(folder);
        }

        public Deck Load()
        {
            string path = Path.Combine(_folder, DeckFileName);
            if (File.Exists(path) == false)
            {
                CreateStarterDeck();
            }

            Deck deck = JsonHelper.Deserialize<Deck>(File.ReadAllText(path));
            if (deck.Screens.Count == 0)
            {
                deck.Screens.Add(new Screen { Id = IdHelper.Create(), Title = Strings.HomeScreenTitle });
            }
            if (deck.Screens.Any(s => s.Id == deck.HomeScreenId) == false)
            {
                deck.HomeScreenId = deck.Screens[0].Id;
            }
            return deck;
        }

        public void Save(Deck deck)
        {
            WriteFile(Path.Combine(_folder, DeckFileName), Encoding.UTF8.GetBytes(JsonHelper.Serialize(deck)));
        }

        public string ReadMarkdown(string file)
        {
            string? path = GetFullPath(file);
            if (path == null || File.Exists(path) == false)
            {
                return string.Empty;
            }
            return File.ReadAllText(path);
        }

        public void WriteMarkdown(string file, string text)
        {
            string path = GetFullPath(file) ?? throw new IOException(string.Format(Strings.FileOutsideDeck, file));
            WriteFile(path, Encoding.UTF8.GetBytes(text));
        }

        public Task<string> ImportMediaAsync(string sourcePath)
        {
            return Task.Run(() => ImportMedia(sourcePath));
        }

        public string? GetFullPath(string file)
        {
            if (string.IsNullOrWhiteSpace(file))
            {
                return null;
            }

            string path = Path.GetFullPath(Path.Combine(_folder, file));
            if (path.StartsWith(_folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }
            return null;
        }

        private string ImportMedia(string sourcePath)
        {
            string folder = Path.Combine(_folder, MediaFolder);
            Directory.CreateDirectory(folder);

            string fileName = Path.GetFileName(sourcePath);
            if (File.Exists(Path.Combine(folder, fileName)))
            {
                fileName = $"{Path.GetFileNameWithoutExtension(sourcePath)}-{IdHelper.Create()}{Path.GetExtension(sourcePath)}";
            }

            File.Copy(sourcePath, Path.Combine(folder, fileName));
            return $"{MediaFolder}/{fileName}";
        }

        // The deck file is written last, so a starter deck that wasn't finished is created again next time.
        private void CreateStarterDeck()
        {
            foreach (string file in StarterDeckHelper.GetFiles().OrderBy(f => f == DeckFileName))
            {
                string path = Path.Combine(_folder, file);
                if (File.Exists(path) == false)
                {
                    WriteFile(path, StarterDeckHelper.Read(file));
                }
            }
        }

        // Writing to a temporary file first means a power cut can't leave a half-written deck.
        private void WriteFile(string path, byte[] content)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? _folder);
            string temporaryPath = path + ".tmp";
            File.WriteAllBytes(temporaryPath, content);
            File.Move(temporaryPath, path, true);
        }
    }
}
