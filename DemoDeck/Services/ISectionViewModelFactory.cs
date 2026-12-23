using DemoDeck.Models;
using DemoDeck.ViewModels;
using DemoDeck.ViewModels.Sections;

namespace DemoDeck.Services
{
    /// <summary>
    /// Creates view models for sections.
    /// </summary>
    public interface ISectionViewModelFactory
    {
        /// <summary>
        /// Creates a section and everything inside it.
        /// </summary>
        SectionViewModel Create(Section section, ScreenEditorViewModel? editor);

        /// <summary>
        /// Creates a section and everything inside it, using any unsaved Markdown in place of the saved files.
        /// </summary>
        SectionViewModel Create(Section section, ScreenEditorViewModel? editor, IReadOnlyDictionary<string, string> unsavedMarkdown);

        /// <summary>
        /// Creates new content of a given type.
        /// </summary>
        SectionContentViewModel CreateContent(SectionType type);
    }
}
