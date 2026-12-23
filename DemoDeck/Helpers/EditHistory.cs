namespace DemoDeck.Helpers
{
    public class EditHistory
    {
        private readonly Stack<string> _undo = new Stack<string>();
        private readonly Stack<string> _redo = new Stack<string>();
        private readonly string _original;
        private string? _lastChange;

        public string Current { get; private set; }
        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;
        public bool IsChanged => Current != _original;

        public EditHistory(string original)
        {
            _original = original;
            Current = original;
        }

        // Consecutive records with the same change name become one undo step, so typing isn't undone letter by letter.
        public void Record(string state, string? change)
        {
            if (state == Current)
            {
                return;
            }

            if (change == null || change != _lastChange)
            {
                _undo.Push(Current);
            }

            Current = state;
            _lastChange = change;
            _redo.Clear();
        }

        public void Undo()
        {
            _redo.Push(Current);
            Current = _undo.Pop();
            _lastChange = null;
        }

        public void Redo()
        {
            _undo.Push(Current);
            Current = _redo.Pop();
            _lastChange = null;
        }
    }
}
