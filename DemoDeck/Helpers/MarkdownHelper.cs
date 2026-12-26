using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace DemoDeck.Helpers
{
    public static class MarkdownHelper
    {
        private static readonly MarkdownPipeline _pipeline = new MarkdownPipelineBuilder().UsePipeTables().UseEmphasisExtras().UseAutoLinks().Build();

        public static MarkdownDocument Parse(string markdown)
        {
            return Markdown.Parse(markdown, _pipeline);
        }

        public static string GetFile(LinkInline link)
        {
            return Uri.UnescapeDataString(link.Url ?? string.Empty);
        }

        public static IEnumerable<string> GetLinkedFiles(string markdown)
        {
            return Parse(markdown).Descendants<LinkInline>().Select(GetFile);
        }
    }
}
