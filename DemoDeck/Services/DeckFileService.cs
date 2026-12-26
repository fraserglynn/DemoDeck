using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace DemoDeck.Services
{
    public class DeckFileService : IDeckFileService
    {
        private const string DeckFileName = "deck.json";

        private readonly string _folder;
        private readonly FileTracker _fileTracker = new FileTracker();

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
                deck.Screens.Add(ScreenHelper.Create(Strings.HomeScreenTitle));
            }
            if (deck.Screens.Any(s => s.Id == deck.HomeScreenId) == false)
            {
                deck.HomeScreenId = deck.Screens[0].Id;
            }
            AddMissingProfiles(deck);

            foreach (string file in FindUsedFiles(deck) ?? new HashSet<string>())
            {
                _fileTracker.Add(file);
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

        public Task RemoveUnusedFilesAsync(Deck deck)
        {
            HashSet<string>? usedFiles = FindUsedFiles(deck);
            return usedFiles == null ? Task.CompletedTask : _fileTracker.DeleteUnusedAsync(usedFiles);
        }

        public string? GetFullPath(string file)
        {
            if (string.IsNullOrWhiteSpace(file))
            {
                return null;
            }

            string path = Path.GetFullPath(Path.Combine(_folder, file));
            return IsInside(_folder, path) ? path : null;
        }

        private string ImportMedia(string sourcePath)
        {
            string source = Path.GetFullPath(sourcePath);
            if (IsInside(_folder, source))
            {
                _fileTracker.Keep(source);
                return GetRelativePath(source);
            }

            string folder = Path.Combine(_folder, DeckFolders.Media);
            Directory.CreateDirectory(folder);

            string? existingPath = FindCopy(source, folder);
            if (existingPath != null)
            {
                return GetRelativePath(existingPath);
            }

            string path = Path.Combine(folder, Path.GetFileName(source));
            if (File.Exists(path))
            {
                path = Path.Combine(folder, $"{Path.GetFileNameWithoutExtension(source)}-{IdHelper.Create()}{Path.GetExtension(source)}");
            }

            _fileTracker.Add(path);
            File.Copy(source, path);
            return GetRelativePath(path);
        }

        // Copies start with the original name, so only those need comparing.
        private string? FindCopy(string source, string folder)
        {
            long length = new FileInfo(source).Length;
            foreach (FileInfo file in new DirectoryInfo(folder).GetFiles($"{Path.GetFileNameWithoutExtension(source)}*{Path.GetExtension(source)}"))
            {
                if (file.Length == length)
                {
                    _fileTracker.Keep(file.FullName);
                    if (File.Exists(file.FullName) && HasSameContent(source, file.FullName))
                    {
                        return file.FullName;
                    }
                }
            }
            return null;
        }

        private static bool HasSameContent(string firstPath, string secondPath)
        {
            using (FileStream first = File.OpenRead(firstPath))
            using (FileStream second = File.OpenRead(secondPath))
            {
                return SHA256.HashData(first).SequenceEqual(SHA256.HashData(second));
            }
        }

        private string GetRelativePath(string path)
        {
            return Path.GetRelativePath(_folder, path).Replace(Path.DirectorySeparatorChar, '/');
        }

        private static bool IsInside(string folder, string path)
        {
            return path.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }

        // Returns null if any Markdown can't be read, because there's no telling which pictures it uses.
        private HashSet<string>? FindUsedFiles(Deck deck)
        {
            List<string> files = new List<string>();
            try
            {
                foreach (FileSection section in deck.Screens.SelectMany(s => SectionHelper.GetAll(s.Root)).OfType<FileSection>())
                {
                    files.Add(section.File);
                    if (section is MarkdownSection)
                    {
                        files.AddRange(MarkdownHelper.GetLinkedFiles(ReadMarkdown(section.File)));
                    }
                }
                return files.Select(GetFullPath).OfType<string>().Where(IsMediaOrMarkdown).ToHashSet(StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
            {
                return null;
            }
        }

        private bool IsMediaOrMarkdown(string path)
        {
            return IsInside(Path.Combine(_folder, DeckFolders.Media), path) || IsInside(Path.Combine(_folder, DeckFolders.Markdown), path);
        }

        // Decks from earlier versions have no profiles, and web sections copied by hand would share one.
        private void AddMissingProfiles(Deck deck)
        {
            HashSet<Guid> usedProfiles = new HashSet<Guid> { Guid.Empty };
            bool isChanged = false;
            foreach (WebSection section in deck.Screens.SelectMany(s => SectionHelper.GetAll(s.Root)).OfType<WebSection>())
            {
                if (usedProfiles.Add(section.ProfileId) == false)
                {
                    section.ProfileId = Guid.NewGuid();
                    isChanged = true;
                }
            }

            if (isChanged)
            {
                try
                {
                    Save(deck);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    // The deck still works without saving them, but websites won't remember visitors after a restart.
                }
            }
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

        // Writing to a temporary file first, and waiting for it to reach the disk, means a power cut can't leave a half-written deck.
        private void WriteFile(string path, byte[] content)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? _folder);
            string temporaryPath = path + ".tmp";
            using (FileStream stream = File.Create(temporaryPath))
            {
                stream.Write(content);
                stream.Flush(true);
            }
            File.Move(temporaryPath, path, true);
        }
    }
}
