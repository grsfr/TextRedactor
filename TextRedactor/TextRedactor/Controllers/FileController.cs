using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;
using TextRedactor.Models;

namespace TextRedactor.Controllers
{
    public class FileController
    {
        private Form form;
        private RichTextBox richTextBox;
        private Document currentDocument;
        private Settings settings;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;

        public FileController(Form form, RichTextBox richTextBox, Document document, Settings settings)
        {
            this.form = form;
            this.richTextBox = richTextBox;
            this.currentDocument = document;
            this.settings = settings;
            InitializeDialogs();
        }

        private void InitializeDialogs()
        {
            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|" +
                                   "RTF файлы (*.rtf)|*.rtf|" +
                                   "Все файлы (*.*)|*.*";
            openFileDialog.FilterIndex = 1;
            openFileDialog.RestoreDirectory = true;

            saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = openFileDialog.Filter;
            saveFileDialog.FilterIndex = 1;
            saveFileDialog.RestoreDirectory = true;
            saveFileDialog.OverwritePrompt = true;
        }

        public async Task<bool> NewFile()
        {
            if (await CheckSaveChanges())
            {
                richTextBox.Clear();
                currentDocument.Clear();
                return true;
            }
            return false;
        }

        public async Task<bool> OpenFile()
        {
            if (!await CheckSaveChanges())
                return false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                return await LoadFile(openFileDialog.FileName);
            }

            return false;
        }

        public async Task<bool> LoadFile(string filePath)
        {
            try
            {
                string extension = Path.GetExtension(filePath).ToLower();

                if (extension == ".rtf")
                {
                    richTextBox.LoadFile(filePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    string content = await Task.Run(() => File.ReadAllText(filePath));
                    richTextBox.Text = content;
                }

                currentDocument.FilePath = filePath;
                currentDocument.Content = richTextBox.Text;
                currentDocument.MarkAsSaved();
                settings.AddRecentFile(filePath);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии файла: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<bool> SaveFile()
        {
            if (string.IsNullOrEmpty(currentDocument.FilePath))
                return await SaveFileAs();

            try
            {
                string filePath = currentDocument.FilePath;
                string extension = Path.GetExtension(filePath).ToLower();

                if (extension == ".rtf")
                {
                    richTextBox.SaveFile(filePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    await Task.Run(() => File.WriteAllText(filePath, richTextBox.Text));
                }

                currentDocument.Content = richTextBox.Text;
                currentDocument.MarkAsSaved();
                settings.AddRecentFile(filePath);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<bool> SaveFileAs()
        {
            saveFileDialog.FileName = currentDocument.FileName;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentDocument.FilePath = saveFileDialog.FileName;
                return await SaveFile();
            }

            return false;
        }

        public async Task<bool> CheckSaveChanges()
        {
            if (!currentDocument.IsModified)
                return true;

            DialogResult result = MessageBox.Show(
                $"Сохранить изменения в файле '{currentDocument.FileName}'?",
                "Сохранение",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            switch (result)
            {
                case DialogResult.Yes:
                    return await SaveFile();
                case DialogResult.No:
                    return true;
                case DialogResult.Cancel:
                    return false;
                default:
                    return false;
            }
        }

        public void Print()
        {
            try
            {
                PrintDocument printDocument = new PrintDocument();
                printDocument.PrintPage += (s, e) =>
                {
                    e.Graphics.DrawString(richTextBox.Text,
                        richTextBox.Font,
                        System.Drawing.Brushes.Black,
                        e.MarginBounds);
                };

                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDocument;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при печати: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ShowPrintPreview()
        {
            try
            {
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                PrintDocument printDocument = new PrintDocument();

                printDocument.PrintPage += (s, e) =>
                {
                    e.Graphics.DrawString(richTextBox.Text,
                        richTextBox.Font,
                        System.Drawing.Brushes.Black,
                        e.MarginBounds);
                };

                previewDialog.Document = printDocument;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при предварительном просмотре: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async void Exit()
        {
            if (await CheckSaveChanges())
            {
                Application.Exit();
            }
        }
    }
}
