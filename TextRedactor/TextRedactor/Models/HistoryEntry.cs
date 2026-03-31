using System;
using System.Collections.Generic;
using System.Linq;

namespace TextRedactor.Models
{
    public class HistoryEntry
    {
        public string Text { get; set; }
        public int SelectionStart { get; set; }
        public int SelectionLength { get; set; }
        public DateTime Timestamp { get; set; }

        public HistoryEntry(string text, int selectionStart, int selectionLength)
        {
            Text = text;
            SelectionStart = selectionStart;
            SelectionLength = selectionLength;
            Timestamp = DateTime.Now;
        }
    }

    public class HistoryManager
    {
        private Stack<HistoryEntry> undoStack = new Stack<HistoryEntry>();
        private Stack<HistoryEntry> redoStack = new Stack<HistoryEntry>();
        private int maxHistorySize = 100;

        public bool CanUndo => undoStack.Count > 0;
        public bool CanRedo => redoStack.Count > 0;

        public void Push(HistoryEntry entry)
        {
            undoStack.Push(entry);
            redoStack.Clear();

            // Ограничиваем размер истории
            if (undoStack.Count > maxHistorySize)
            {
                var list = undoStack.ToList();
                list.RemoveAt(list.Count - 1);
                undoStack = new Stack<HistoryEntry>(list.AsEnumerable().Reverse());
            }
        }

        public HistoryEntry Undo()
        {
            if (!CanUndo)
                return null;

            var entry = undoStack.Pop();
            redoStack.Push(entry);
            return entry;
        }

        public HistoryEntry Redo()
        {
            if (!CanRedo)
                return null;

            var entry = redoStack.Pop();
            undoStack.Push(entry);
            return entry;
        }

        public void Clear()
        {
            undoStack.Clear();
            redoStack.Clear();
        }
    }
}
