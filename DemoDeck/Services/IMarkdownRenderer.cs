using System.Windows.Documents;

namespace DemoDeck.Services
{
    /// <summary>
    /// Turns Markdown into a document that uses the deck's theme.
    /// </summary>
    public interface IMarkdownRenderer
    {
        /// <summary>
        /// Creates a document from Markdown text.
        /// </summary>
        FlowDocument Render(string markdown);
    }
}
