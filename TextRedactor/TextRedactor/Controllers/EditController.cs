using System;
using System.Windows.Forms;
using TextRedactor.Models;

namespace TextRedactor.Controllers
{
    public class EditController
    {
        private RichTextBox richTextBox;
        private HistoryManager history;
        private Timer undoDelayTimer;

        public EditController(RichTextBox rtb, HistoryManager history)
        {
            this.richTextBox = rtb;
            this.history = history;

            // Таймер для группировки изменений
            undoDelayTimer = new Timer();
            undoDelayTimer.Interval = 500;
            undoDelayTimer.Tick += (s, e) =>
            {
                undoDelayTimer.Stop();
                SaveStateForUndo();
            };

            richTextBox.TextChanged += (s, e) =>
            {
                undoDelayTimer.Stop();
                undoDelayTimer.Start();
            };
        }

        private void SaveStateForUndo()
        {
            history.Push(new HistoryEntry(
                richTextBox.Text,
                richTextBox.SelectionStart,
                richTextBox.SelectionLength
            ));
        }

        public void Undo()
        {
            var entry = history.Undo();
            if (entry != null)
            {
                richTextBox.Text = entry.Text;
                richTextBox.SelectionStart = entry.SelectionStart;
                richTextBox.SelectionLength = entry.SelectionLength;
            }
        }

        public void Redo()
        {
            var entry = history.Redo();
            if (entry != null)
            {
                richTextBox.Text = entry.Text;
                richTextBox.SelectionStart = entry.SelectionStart;
                richTextBox.SelectionLength = entry.SelectionLength;
            }
        }

        public void Cut()
        {
            if (richTextBox.SelectionLength > 0)
            {
                richTextBox.Cut();
                SaveStateForUndo();
            }
        }

        public void Copy()
        {
            if (richTextBox.SelectionLength > 0)
                richTextBox.Copy();
        }

        public void Paste()
        {
            if (Clipboard.ContainsText())
            {
                richTextBox.Paste();
                SaveStateForUndo();
            }
        }

        public void Delete()
        {
            if (richTextBox.SelectionLength > 0)
            {
                int start = richTextBox.SelectionStart;
                int length = richTextBox.SelectionLength;

                SaveStateForUndo();
                richTextBox.Text = richTextBox.Text.Remove(start, length);
                richTextBox.SelectionStart = start;
            }
        }

        public void SelectAll()
        {
            richTextBox.SelectAll();
        }

        public void Find(string searchText, bool matchCase = false)
        {
            int startIndex = richTextBox.SelectionStart + richTextBox.SelectionLength;
            RichTextBoxFinds options = RichTextBoxFinds.None;

            if (matchCase)
                options |= RichTextBoxFinds.MatchCase;

            int index = richTextBox.Find(searchText, startIndex, options);

            if (index == -1 && startIndex > 0)
            {
                // Ищем с начала документа
                index = richTextBox.Find(searchText, 0, options);
            }

            if (index != -1)
            {
                richTextBox.Select(index, searchText.Length);
                richTextBox.ScrollToCaret();
            }
            else
            {
                MessageBox.Show($"Текст '{searchText}' не найден.", "Поиск",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void Replace(string searchText, string replaceText, bool matchCase = false)
        {
            if (richTextBox.SelectedText == searchText)
            {
                SaveStateForUndo();
                richTextBox.SelectedText = replaceText;
            }

            Find(searchText, matchCase);
        }

        public void ReplaceAll(string searchText, string replaceText, bool matchCase = false)
        {
            SaveStateForUndo();

            string text = richTextBox.Text;
            StringComparison comparison = matchCase ?
                StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            int count = 0;
            int index = 0;
            while ((index = text.IndexOf(searchText, index, comparison)) != -1)
            {
                text = text.Remove(index, searchText.Length);
                text = text.Insert(index, replaceText);
                index += replaceText.Length;
                count++;
            }

            richTextBox.Text = text;

            MessageBox.Show($"Заменено вхождений: {count}", "Замена",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
