using DemoDeck.Helpers;
using DemoDeck.Views.Converters;
using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using MarkdigBlock = Markdig.Syntax.Block;
using MarkdigInline = Markdig.Syntax.Inlines.Inline;
using MarkdigTable = Markdig.Extensions.Tables.Table;
using MarkdigTableCell = Markdig.Extensions.Tables.TableCell;
using MarkdigTableRow = Markdig.Extensions.Tables.TableRow;
using WpfBlock = System.Windows.Documents.Block;
using WpfInline = System.Windows.Documents.Inline;
using WpfTable = System.Windows.Documents.Table;
using WpfTableCell = System.Windows.Documents.TableCell;
using WpfTableRow = System.Windows.Documents.TableRow;

namespace DemoDeck.Services
{
    public class MarkdownRenderer : IMarkdownRenderer
    {
        private static readonly double[] _headingScales = { 2.2, 1.7, 1.4, 1.2, 1.1, 1.0 };

        private readonly IDeckFileService _deckFileService;
        private readonly MarkdownPipeline _pipeline = new MarkdownPipelineBuilder().UsePipeTables().UseEmphasisExtras().UseAutoLinks().Build();

        public MarkdownRenderer(IDeckFileService deckFileService)
        {
            _deckFileService = deckFileService;
        }

        public FlowDocument Render(string markdown)
        {
            FlowDocument document = new FlowDocument
            {
                PagePadding = new Thickness(40),
                TextAlignment = TextAlignment.Left
            };
            document.SetResourceReference(FlowDocument.FontFamilyProperty, ThemeKeys.FontFamily);
            document.SetResourceReference(FlowDocument.FontSizeProperty, ThemeKeys.TextSize);
            document.SetResourceReference(FlowDocument.ForegroundProperty, ThemeKeys.Text);

            AddBlocks(document.Blocks, Markdown.Parse(markdown, _pipeline));
            return document;
        }

        private void AddBlocks(BlockCollection blocks, ContainerBlock container)
        {
            foreach (MarkdigBlock block in container)
            {
                WpfBlock? wpfBlock = CreateBlock(block);
                if (wpfBlock != null)
                {
                    blocks.Add(wpfBlock);
                }
            }
        }

        private WpfBlock? CreateBlock(MarkdigBlock block)
        {
            switch (block)
            {
                case HeadingBlock heading:
                    return CreateHeading(heading);
                case ParagraphBlock paragraph:
                    return CreateParagraph(paragraph.Inline);
                case ListBlock list:
                    return CreateList(list);
                case QuoteBlock quote:
                    return CreateQuote(quote);
                case CodeBlock code:
                    return CreateCode(code);
                case MarkdigTable table:
                    return CreateTable(table);
                case ThematicBreakBlock:
                    return CreateLine();
                default:
                    return null;
            }
        }

        private Paragraph CreateParagraph(ContainerInline? content)
        {
            Paragraph paragraph = new Paragraph { Margin = new Thickness(0, 0, 0, 16) };
            AddInlines(paragraph.Inlines, content);
            return paragraph;
        }

        private Paragraph CreateHeading(HeadingBlock heading)
        {
            Paragraph paragraph = CreateParagraph(heading.Inline);
            paragraph.FontWeight = FontWeights.SemiBold;
            paragraph.SetResourceReference(TextElement.ForegroundProperty, ThemeKeys.Accent);
            BindFontSize(paragraph, _headingScales[heading.Level - 1]);
            return paragraph;
        }

        // Binding to the document keeps headings in proportion when the theme's text size changes.
        private static void BindFontSize(Paragraph paragraph, double scale)
        {
            Binding binding = new Binding(nameof(FlowDocument.FontSize))
            {
                RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(FlowDocument), 1),
                Converter = new ScaleConverter(),
                ConverterParameter = scale
            };
            paragraph.SetBinding(TextElement.FontSizeProperty, binding);
        }

        private List CreateList(ListBlock listBlock)
        {
            List list = new List
            {
                Margin = new Thickness(0, 0, 0, 16),
                MarkerStyle = listBlock.IsOrdered ? TextMarkerStyle.Decimal : TextMarkerStyle.Disc
            };
            if (int.TryParse(listBlock.OrderedStart, out int start) && start > 0)
            {
                list.StartIndex = start;
            }

            foreach (MarkdigBlock item in listBlock)
            {
                if (item is ListItemBlock itemBlock)
                {
                    ListItem listItem = new ListItem();
                    AddBlocks(listItem.Blocks, itemBlock);
                    foreach (WpfBlock child in listItem.Blocks)
                    {
                        child.Margin = new Thickness(0, 0, 0, 6);
                    }
                    list.ListItems.Add(listItem);
                }
            }
            return list;
        }

        private System.Windows.Documents.Section CreateQuote(QuoteBlock quote)
        {
            System.Windows.Documents.Section section = new System.Windows.Documents.Section
            {
                BorderThickness = new Thickness(6, 0, 0, 0),
                Padding = new Thickness(20, 0, 0, 0),
                Margin = new Thickness(0, 0, 0, 16),
                FontStyle = FontStyles.Italic
            };
            section.SetResourceReference(WpfBlock.BorderBrushProperty, ThemeKeys.Accent);
            AddBlocks(section.Blocks, quote);
            return section;
        }

        private static Paragraph CreateCode(CodeBlock code)
        {
            Paragraph paragraph = new Paragraph(new Run(code.Lines.ToString()))
            {
                FontFamily = new FontFamily("Consolas"),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 16)
            };
            paragraph.SetResourceReference(TextElement.BackgroundProperty, ThemeKeys.Background);
            return paragraph;
        }

        private static BlockUIContainer CreateLine()
        {
            Border line = new Border { Height = 2, Opacity = 0.3 };
            line.SetResourceReference(Border.BackgroundProperty, ThemeKeys.Text);
            return new BlockUIContainer(line) { Margin = new Thickness(0, 8, 0, 24) };
        }

        private WpfTable CreateTable(MarkdigTable markdigTable)
        {
            WpfTable table = new WpfTable { CellSpacing = 0, Margin = new Thickness(0, 0, 0, 16) };
            TableRowGroup group = new TableRowGroup();
            table.RowGroups.Add(group);

            foreach (MarkdigBlock rowBlock in markdigTable)
            {
                if (rowBlock is MarkdigTableRow markdigRow)
                {
                    group.Rows.Add(CreateTableRow(markdigRow));
                }
            }
            return table;
        }

        private WpfTableRow CreateTableRow(MarkdigTableRow markdigRow)
        {
            WpfTableRow row = new WpfTableRow();
            if (markdigRow.IsHeader)
            {
                row.FontWeight = FontWeights.SemiBold;
            }

            foreach (MarkdigBlock cellBlock in markdigRow)
            {
                if (cellBlock is MarkdigTableCell markdigCell)
                {
                    WpfTableCell cell = new WpfTableCell { Padding = new Thickness(8), BorderThickness = new Thickness(0, 0, 0, 1) };
                    cell.SetResourceReference(WpfTableCell.BorderBrushProperty, ThemeKeys.Accent);
                    AddBlocks(cell.Blocks, markdigCell);
                    foreach (WpfBlock child in cell.Blocks)
                    {
                        child.Margin = new Thickness(0);
                    }
                    row.Cells.Add(cell);
                }
            }
            return row;
        }

        private void AddInlines(InlineCollection inlines, ContainerInline? container)
        {
            if (container == null)
            {
                return;
            }

            foreach (MarkdigInline inline in container)
            {
                inlines.Add(CreateInline(inline));
            }
        }

        private WpfInline CreateInline(MarkdigInline inline)
        {
            switch (inline)
            {
                case LiteralInline literal:
                    return new Run(literal.Content.ToString());
                case LineBreakInline lineBreak:
                    return lineBreak.IsHard ? new LineBreak() : new Run(" ");
                case CodeInline code:
                    return new Run(code.Content) { FontFamily = new FontFamily("Consolas") };
                case HtmlEntityInline entity:
                    return new Run(entity.Transcoded.ToString());
                case AutolinkInline autolink:
                    return new Run(autolink.Url);
                case LinkInline { IsImage: true } image:
                    return CreateImage(image);
                case EmphasisInline emphasis:
                    return CreateEmphasis(emphasis);
                case ContainerInline container:
                    return CreateSpan(container);
                default:
                    return new Run(string.Empty);
            }
        }

        private Span CreateSpan(ContainerInline container)
        {
            Span span = new Span();
            AddInlines(span.Inlines, container);
            return span;
        }

        private Span CreateEmphasis(EmphasisInline emphasis)
        {
            Span span = CreateSpan(emphasis);
            if (emphasis.DelimiterChar == '~')
            {
                span.TextDecorations = TextDecorations.Strikethrough;
            }
            else if (emphasis.DelimiterCount == 2)
            {
                span.FontWeight = FontWeights.Bold;
            }
            else
            {
                span.FontStyle = FontStyles.Italic;
            }
            return span;
        }

        private WpfInline CreateImage(LinkInline link)
        {
            string file = Uri.UnescapeDataString(link.Url ?? string.Empty);
            ImageSource? source = ImageHelper.Load(_deckFileService.GetFullPath(file));
            if (source == null)
            {
                return CreateSpan(link);
            }
            return new InlineUIContainer(new Image { Source = source, StretchDirection = StretchDirection.DownOnly });
        }
    }
}
