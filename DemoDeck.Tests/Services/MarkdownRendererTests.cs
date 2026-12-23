using DemoDeck.Services;
using DemoDeck.Tests.Helpers;
using System.Windows;
using System.Windows.Documents;

namespace DemoDeck.Tests.Services
{
    public class MarkdownRendererTests
    {
        [Fact]
        public void Render_CreatesEachKindOfBlock()
        {
            string markdown = "# Heading\n\nSome **bold** and *italic* [link](https://example.com)\n\n- one\n- two\n\n3. three\n\n> quote\n\n```\ncode\n```\n\n---\n\n| A | B |\n|---|---|\n| 1 | 2 |\n\n![missing](media/missing.png)";

            StaHelper.Run(() =>
            {
                using TestDeck deck = new TestDeck();
                FlowDocument document = new MarkdownRenderer(deck.Files).Render(markdown);

                Type[] expected = { typeof(Paragraph), typeof(Paragraph), typeof(List), typeof(List), typeof(Section), typeof(Paragraph), typeof(BlockUIContainer), typeof(Table), typeof(Paragraph) };
                Assert.Equal(expected, document.Blocks.Select(b => b.GetType()));

                string text = new TextRange(document.ContentStart, document.ContentEnd).Text;
                Assert.Contains("Some bold and italic link", text);
                Assert.Contains("missing", text);
                Assert.Equal(3, document.Blocks.OfType<List>().Last().StartIndex);
            });
        }
    }
}
