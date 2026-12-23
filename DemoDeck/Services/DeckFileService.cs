using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using System.IO;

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
                return CreateStarterDeck();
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
            WriteFile(Path.Combine(_folder, DeckFileName), JsonHelper.Serialize(deck));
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
            WriteFile(path, text);
        }

        public string ImportMedia(string sourcePath)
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

        private Deck CreateStarterDeck()
        {
            MarkdownSection welcome = new MarkdownSection { File = "markdown/welcome.md" };
            Screen home = new Screen { Id = IdHelper.Create(), Title = Strings.HomeScreenTitle, Root = welcome };
            Deck deck = new Deck { HomeScreenId = home.Id };
            deck.Screens.Add(home);

            WriteMarkdown(welcome.File, Strings.WelcomeMarkdown);
            Save(deck);
            return deck;
        }

        // Writing to a temporary file first means a power cut can't leave a half-written deck.
        private void WriteFile(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? _folder);
            string temporaryPath = path + ".tmp";
            File.WriteAllText(temporaryPath, text);
            File.Move(temporaryPath, path, true);
        }
    }
}
