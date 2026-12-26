using DemoDeck.Models;
using DemoDeck.Tests.Helpers;
using DemoDeck.Tests.Models;
using DemoDeck.ViewModels;
using DemoDeck.ViewModels.Sections;
using System.IO;
using System.Windows;

namespace DemoDeck.Tests.ViewModels.Sections
{
    // These go through every section type, so a new one that has been missed somewhere fails here.
    public class SectionTypeTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();

        public static TheoryData<SectionType> AllTypes => new TheoryData<SectionType>(Enum.GetValues<SectionType>());

        public void Dispose()
        {
            _deck.Dispose();
        }

        [Theory]
        [MemberData(nameof(AllTypes))]
        public void EveryType_CanBeChosenAndSaved(SectionType type)
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            Assert.Single(editor.Layout.SectionTypes, t => t.Value == type);

            editor.Layout.SelectedType = type;
            Assert.Equal(type, editor.Layout.SelectedType);

            editor.Save.Execute(null);
            Section saved = _deck.Files.Load().Screens[0].Root;
            ContentSectionViewModel loaded = Assert.IsType<ContentSectionViewModel>(_deck.SectionFactory.Create(saved, null));
            Assert.Equal(type, loaded.Content.Type);
        }

        [Theory]
        [MemberData(nameof(AllTypes))]
        public void EveryType_HasTemplates(SectionType type)
        {
            string content = _deck.SectionFactory.CreateContent(type).GetType().FullName ?? string.Empty;

            Assert.Contains(content, ReadCompiledView("Templates"));
            Assert.Contains(content, ReadCompiledView("ScreenEditorView"));
        }

        [Fact]
        public void UnknownTypes_AreErrors()
        {
            Assert.Throws<NotSupportedException>(() => _deck.SectionFactory.CreateContent((SectionType)(-1)));
            Assert.Throws<NotSupportedException>(() => _deck.SectionFactory.Create(new TestSection(), null));
        }

        // A compiled view includes the name of every type it uses. Opening the view instead would need the whole app running.
        private static string ReadCompiledView(string name)
        {
            Uri address = new Uri($"/DemoDeck;component/Views/{name}.xaml", UriKind.Relative);
            using (StreamReader reader = new StreamReader(Application.GetResourceStream(address).Stream))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
