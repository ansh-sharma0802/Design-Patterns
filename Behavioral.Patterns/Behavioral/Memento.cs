namespace Behavioral
{
    interface ITextEditorMemento
    {
    }

    class TextEditor
    {
        private sealed class Memento : ITextEditorMemento
        {
            private readonly string _text;

            public Memento(string text)
            {
                _text = text;
            }

            public void RestoreTo(TextEditor editor)
            {
                editor._text = _text;
            }
        }

        private string _text = string.Empty;

        public string Text => _text;

        public void Write(string text)
        {
            ArgumentNullException.ThrowIfNull(text);

            _text += text;
        }

        public ITextEditorMemento Save()
        {
            return new Memento(_text);
        }

        public void Restore(ITextEditorMemento memento)
        {
            ArgumentNullException.ThrowIfNull(memento);

            if (memento is not Memento snapshot)
            {
                throw new ArgumentException("The memento was not created by this text editor.", nameof(memento));
            }

            snapshot.RestoreTo(this);
        }
    }

    class TextEditorHistory
    {
        private readonly Stack<ITextEditorMemento> _mementos = new();

        public void Save(TextEditor editor)
        {
            ArgumentNullException.ThrowIfNull(editor);

            _mementos.Push(editor.Save());
        }

        public bool Restore(TextEditor editor)
        {
            ArgumentNullException.ThrowIfNull(editor);

            if (!_mementos.TryPop(out ITextEditorMemento? memento))
            {
                return false;
            }

            editor.Restore(memento);
            return true;
        }
    }

    internal static class MementoDemo
    {
        public static void Main()
        {
            TextEditor editor = new();
            TextEditorHistory history = new();

            editor.Write("Hello");
            Console.WriteLine($"Initial text: {editor.Text}");

            history.Save(editor);
            editor.Write(", world!");
            Console.WriteLine($"Edited text: {editor.Text}");

            // Further edits do not change the snapshot held by the caretaker.
            editor.Write(" This text will be discarded.");

            if (history.Restore(editor))
            {
                Console.WriteLine($"Restored text: {editor.Text}");
            }

            TextEditor emptyEditor = new();
            TextEditorHistory emptyHistory = new();
            emptyHistory.Save(emptyEditor);
            emptyEditor.Write("Temporary text");
            emptyHistory.Restore(emptyEditor);
            Console.WriteLine($"Restored empty text: '{emptyEditor.Text}'");

            // With no saved state, Restore returns false and leaves the editor unchanged.
            Console.WriteLine($"Restore without saved state succeeded: {emptyHistory.Restore(emptyEditor)}");
        }

        // Keep this demonstration selectable without introducing another active entry point.
        //static void Main()
        //{
        //    Run();
        //}
    }
}
