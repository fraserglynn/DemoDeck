using DemoDeck.Helpers;

namespace DemoDeck.Tests.Helpers
{
    public class EditHistoryTests
    {
        [Fact]
        public void UndoAndRedo_MoveBetweenStates()
        {
            EditHistory history = new EditHistory("one");
            history.Record("two", null);

            history.Undo();
            Assert.Equal("one", history.Current);
            Assert.False(history.IsChanged);

            history.Redo();
            Assert.Equal("two", history.Current);
            Assert.True(history.IsChanged);
        }

        [Fact]
        public void Record_JoinsRepeatedChangesIntoOneStep()
        {
            EditHistory history = new EditHistory("");
            history.Record("a", "typing");
            history.Record("ab", "typing");
            history.Record("abc", "other");

            history.Undo();
            Assert.Equal("ab", history.Current);
            history.Undo();
            Assert.Equal("", history.Current);
            Assert.False(history.CanUndo);
        }

        [Fact]
        public void Record_ClearsRedo()
        {
            EditHistory history = new EditHistory("one");
            history.Record("two", null);
            history.Undo();
            history.Record("three", null);

            Assert.False(history.CanRedo);
        }
    }
}
