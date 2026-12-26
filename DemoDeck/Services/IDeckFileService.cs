using DemoDeck.Models;

namespace DemoDeck.Services
{
    /// <summary>
    /// Reads and writes the deck folder.
    /// </summary>
    public interface IDeckFileService
    {
        /// <summary>
        /// Loads the deck, creating a starter deck if there isn't one.
        /// </summary>
        Deck Load();

        /// <summary>
        /// Saves the deck.
        /// </summary>
        void Save(Deck deck);

        /// <summary>
        /// Reads a Markdown file, or returns empty text if it is missing.
        /// </summary>
        string ReadMarkdown(string file);

        /// <summary>
        /// Writes a Markdown file.
        /// </summary>
        void WriteMarkdown(string file, string text);

        /// <summary>
        /// Copies a media file into the deck and returns its path relative to the deck folder.
        /// </summary>
        Task<string> ImportMediaAsync(string sourcePath);

        /// <summary>
        /// Gets the full path of a deck file, or null if it is outside the deck folder.
        /// </summary>
        string? GetFullPath(string file);
    }
}
