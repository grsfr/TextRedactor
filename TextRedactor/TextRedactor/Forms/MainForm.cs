using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TextRedactor.Models;
using TextRedactor.Controllers;

namespace TextRedactor.Forms
{
    public partial class MainForm : Form
    {
        // Контролы интерфейса
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private RichTextBox richTextBox;
        private StatusStrip statusStrip;

        // Контролы статус-бара
        private ToolStripStatusLabel lblCursorPosition;
        private ToolStripStatusLabel lblCharCount;
        private ToolStripStatusLabel lblWordCount;
        private ToolStripStatusLabel lblCapsLock;
        private ToolStripStatusLabel lblNumLock;
        private ToolStripStatusLabel lblModified;

        // Модели и контроллеры
        private Document currentDocument;
        private Settings settings;
        private HistoryManager history;
        private FileController fileController;
        private EditController editController;
        private FormatController formatController;

        // Элементы меню для обновления
        private ToolStripMenuItem wordWrapMenuItem;
        private ToolStripMenuItem toolbarMenuItem;
        private ToolStripMenuItem statusbarMenuItem;
        private ToolStripMenuItem recentFilesMenu;

        // Элементы панели инструментов
        private ToolStripButton btnBold;
        private ToolStripButton btnItalic;
        private ToolStripButton btnUnderline;
        private ToolStripComboBox cmbFonts;
        private ToolStripComboBox cmbSize;

        public MainForm()
        {
            InitializeComponent();
            InitializeModels();
            CreateRichTextBox();
            CreateStatusStrip();
            CreateToolStrip();
            CreateMenuStrip();
            LoadSettings();
            UpdateUI();
        }

        private void InitializeComponent()
        {
            this.Text = "Текстовый редактор";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Icon = SystemIcons.Application;
        }

        private void InitializeModels()
        {
            currentDocument = new Document();
            settings = Settings.Load();
            history = new HistoryManager();
        }

        private void CreateRichTextBox()
        {
            richTextBox = new RichTextBox();
            richTextBox.Dock = DockStyle.Fill;
            richTextBox.Font = new Font(settings.FontName, settings.FontSize);
            richTextBox.ForeColor = settings.TextColor;
            richTextBox.BackColor = settings.BackColor;
            richTextBox.WordWrap = settings.WordWrap;
            richTextBox.AcceptsTab = true;
            richTextBox.DetectUrls = true;

            // Инициализируем контроллеры после создания richTextBox
            fileController = new FileController(this, richTextBox, currentDocument, settings);
            editController = new EditController(richTextBox, history);
            formatController = new FormatController(richTextBox);

            // События
            richTextBox.TextChanged += RichTextBox_TextChanged;
            richTextBox.SelectionChanged += RichTextBox_SelectionChanged;
            richTextBox.KeyDown += RichTextBox_KeyDown;
            richTextBox.LinkClicked += RichTextBox_LinkClicked;

            this.Controls.Add(richTextBox);
        }

        private void CreateMenuStrip()
        {
            menuStrip = new MenuStrip();

            // === Меню "Файл" ===
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("&Файл");

            ToolStripMenuItem newMenuItem = new ToolStripMenuItem("&Создать");
            newMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newMenuItem.Click += NewMenuItem_Click;

            ToolStripMenuItem openMenuItem = new ToolStripMenuItem("&Открыть");
            openMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openMenuItem.Click += OpenMenuItem_Click;

            ToolStripMenuItem saveMenuItem = new ToolStripMenuItem("&Сохранить");
            saveMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveMenuItem.Click += SaveMenuItem_Click;

            ToolStripMenuItem saveAsMenuItem = new ToolStripMenuItem("Сохранить &как...");
            saveAsMenuItem.Click += SaveAsMenuItem_Click;

            ToolStripSeparator separator1 = new ToolStripSeparator();

            ToolStripMenuItem printMenuItem = new ToolStripMenuItem("&Печать");
            printMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            printMenuItem.Click += PrintMenuItem_Click;

            ToolStripMenuItem printPreviewMenuItem = new ToolStripMenuItem("Предварительный просмотр");
            printPreviewMenuItem.Click += PrintPreviewMenuItem_Click;

            ToolStripSeparator separator2 = new ToolStripSeparator();

            recentFilesMenu = new ToolStripMenuItem("&Недавние файлы");

            ToolStripSeparator separator3 = new ToolStripSeparator();

            ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("В&ыход");
            exitMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            exitMenuItem.Click += ExitMenuItem_Click;

            fileMenu.DropDownItems.AddRange(new ToolStripItem[] {
                newMenuItem, openMenuItem, saveMenuItem, saveAsMenuItem,
                separator1, printMenuItem, printPreviewMenuItem,
                separator2, recentFilesMenu, separator3, exitMenuItem
            });

            // === Меню "Правка" ===
            ToolStripMenuItem editMenu = new ToolStripMenuItem("&Правка");

            ToolStripMenuItem undoMenuItem = new ToolStripMenuItem("&Отменить");
            undoMenuItem.ShortcutKeys = Keys.Control | Keys.Z;
            undoMenuItem.Click += UndoMenuItem_Click;

            ToolStripMenuItem redoMenuItem = new ToolStripMenuItem("&Повторить");
            redoMenuItem.ShortcutKeys = Keys.Control | Keys.Y;
            redoMenuItem.Click += RedoMenuItem_Click;

            ToolStripSeparator separator4 = new ToolStripSeparator();

            ToolStripMenuItem cutMenuItem = new ToolStripMenuItem("Вырезать");
            cutMenuItem.ShortcutKeys = Keys.Control | Keys.X;
            cutMenuItem.Click += CutMenuItem_Click;

            ToolStripMenuItem copyMenuItem = new ToolStripMenuItem("Копировать");
            copyMenuItem.ShortcutKeys = Keys.Control | Keys.C;
            copyMenuItem.Click += CopyMenuItem_Click;

            ToolStripMenuItem pasteMenuItem = new ToolStripMenuItem("Вставить");
            pasteMenuItem.ShortcutKeys = Keys.Control | Keys.V;
            pasteMenuItem.Click += PasteMenuItem_Click;

            ToolStripMenuItem deleteMenuItem = new ToolStripMenuItem("Удалить");
            deleteMenuItem.ShortcutKeys = Keys.Delete;
            deleteMenuItem.Click += DeleteMenuItem_Click;

            ToolStripSeparator separator5 = new ToolStripSeparator();

            ToolStripMenuItem selectAllMenuItem = new ToolStripMenuItem("Выделить всё");
            selectAllMenuItem.ShortcutKeys = Keys.Control | Keys.A;
            selectAllMenuItem.Click += SelectAllMenuItem_Click;

            ToolStripMenuItem findMenuItem = new ToolStripMenuItem("Найти...");
            findMenuItem.ShortcutKeys = Keys.Control | Keys.F;
            findMenuItem.Click += FindMenuItem_Click;

            ToolStripMenuItem replaceMenuItem = new ToolStripMenuItem("Заменить...");
            replaceMenuItem.ShortcutKeys = Keys.Control | Keys.H;
            replaceMenuItem.Click += ReplaceMenuItem_Click;

            editMenu.DropDownItems.AddRange(new ToolStripItem[] {
                undoMenuItem, redoMenuItem, separator4,
                cutMenuItem, copyMenuItem, pasteMenuItem, deleteMenuItem,
                separator5, selectAllMenuItem, findMenuItem, replaceMenuItem
            });

            // === Меню "Формат" ===
            ToolStripMenuItem formatMenu = new ToolStripMenuItem("&Формат");

            ToolStripMenuItem fontMenuItem = new ToolStripMenuItem("&Шрифт...");
            fontMenuItem.Click += FontMenuItem_Click;

            ToolStripMenuItem textColorMenuItem = new ToolStripMenuItem("&Цвет текста...");
            textColorMenuItem.Click += TextColorMenuItem_Click;

            ToolStripMenuItem backColorMenuItem = new ToolStripMenuItem("Цвет &фона...");
            backColorMenuItem.Click += BackColorMenuItem_Click;

            ToolStripSeparator separator6 = new ToolStripSeparator();

            wordWrapMenuItem = new ToolStripMenuItem("Перенос по словам");
            wordWrapMenuItem.CheckOnClick = true;
            wordWrapMenuItem.Checked = settings.WordWrap;
            wordWrapMenuItem.Click += WordWrapMenuItem_Click;

            formatMenu.DropDownItems.AddRange(new ToolStripItem[] {
                fontMenuItem, textColorMenuItem, backColorMenuItem,
                separator6, wordWrapMenuItem
            });

            // === Меню "Вид" ===
            ToolStripMenuItem viewMenu = new ToolStripMenuItem("&Вид");

            toolbarMenuItem = new ToolStripMenuItem("Панель инструментов");
            toolbarMenuItem.CheckOnClick = true;
            toolbarMenuItem.Checked = settings.ShowToolbar;
            toolbarMenuItem.Click += (s, e) => {
                toolStrip.Visible = toolbarMenuItem.Checked;
                settings.ShowToolbar = toolbarMenuItem.Checked;
            };

            statusbarMenuItem = new ToolStripMenuItem("Строка состояния");
            statusbarMenuItem.CheckOnClick = true;
            statusbarMenuItem.Checked = settings.ShowStatusBar;
            statusbarMenuItem.Click += (s, e) => {
                statusStrip.Visible = statusbarMenuItem.Checked;
                settings.ShowStatusBar = statusbarMenuItem.Checked;
            };

            ToolStripSeparator separator7 = new ToolStripSeparator();

            ToolStripMenuItem zoomMenu = new ToolStripMenuItem("Масштаб");

            ToolStripMenuItem zoomInMenuItem = new ToolStripMenuItem("Увеличить");
            zoomInMenuItem.ShortcutKeys = Keys.Control | Keys.Oemplus;
            zoomInMenuItem.Click += (s, e) => richTextBox.ZoomFactor *= 1.1f;

            ToolStripMenuItem zoomOutMenuItem = new ToolStripMenuItem("Уменьшить");
            zoomOutMenuItem.ShortcutKeys = Keys.Control | Keys.OemMinus;
            zoomOutMenuItem.Click += (s, e) => richTextBox.ZoomFactor /= 1.1f;

            ToolStripMenuItem zoomResetMenuItem = new ToolStripMenuItem("Сбросить");
            zoomResetMenuItem.ShortcutKeys = Keys.Control | Keys.D0;
            zoomResetMenuItem.Click += (s, e) => richTextBox.ZoomFactor = 1.0f;

            zoomMenu.DropDownItems.AddRange(new ToolStripItem[] {
                zoomInMenuItem, zoomOutMenuItem, zoomResetMenuItem
            });

            viewMenu.DropDownItems.AddRange(new ToolStripItem[] {
                toolbarMenuItem, statusbarMenuItem, separator7, zoomMenu
            });

            // === Меню "Справка" ===
            ToolStripMenuItem helpMenu = new ToolStripMenuItem("&Справка");

            ToolStripMenuItem helpMenuItem = new ToolStripMenuItem("&Помощь");
            helpMenuItem.ShortcutKeys = Keys.F1;
            helpMenuItem.Click += HelpMenuItem_Click;

            ToolStripSeparator separator8 = new ToolStripSeparator();

            ToolStripMenuItem aboutMenuItem = new ToolStripMenuItem("&О программе");
            aboutMenuItem.Click += AboutMenuItem_Click;

            helpMenu.DropDownItems.AddRange(new ToolStripItem[] {
                helpMenuItem, separator8, aboutMenuItem
            });

            // Добавляем все меню в MenuStrip
            menuStrip.Items.AddRange(new ToolStripItem[] {
                fileMenu, editMenu, formatMenu, viewMenu, helpMenu
            });

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        private void CreateToolStrip()
        {
            toolStrip = new ToolStrip();
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.RenderMode = ToolStripRenderMode.System;
            toolStrip.ImageScalingSize = new Size(16, 16);

            // Группа "Файл"
            ToolStripButton btnNew = new ToolStripButton();
            btnNew.Text = "Создать";
            btnNew.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnNew.ToolTipText = "Создать новый документ (Ctrl+N)";
            btnNew.Click += NewMenuItem_Click;

            ToolStripButton btnOpen = new ToolStripButton();
            btnOpen.Text = "Открыть";
            btnOpen.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnOpen.ToolTipText = "Открыть файл (Ctrl+O)";
            btnOpen.Click += OpenMenuItem_Click;

            ToolStripButton btnSave = new ToolStripButton();
            btnSave.Text = "Сохранить";
            btnSave.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSave.ToolTipText = "Сохранить документ (Ctrl+S)";
            btnSave.Click += SaveMenuItem_Click;

            ToolStripButton btnPrint = new ToolStripButton();
            btnPrint.Text = "Печать";
            btnPrint.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnPrint.ToolTipText = "Печать документа (Ctrl+P)";
            btnPrint.Click += PrintMenuItem_Click;

            toolStrip.Items.Add(btnNew);
            toolStrip.Items.Add(btnOpen);
            toolStrip.Items.Add(btnSave);
            toolStrip.Items.Add(btnPrint);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Группа "Правка"
            ToolStripButton btnCut = new ToolStripButton();
            btnCut.Text = "Вырезать";
            btnCut.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCut.ToolTipText = "Вырезать выделенный текст (Ctrl+X)";
            btnCut.Click += CutMenuItem_Click;

            ToolStripButton btnCopy = new ToolStripButton();
            btnCopy.Text = "Копировать";
            btnCopy.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCopy.ToolTipText = "Копировать выделенный текст (Ctrl+C)";
            btnCopy.Click += CopyMenuItem_Click;

            ToolStripButton btnPaste = new ToolStripButton();
            btnPaste.Text = "Вставить";
            btnPaste.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnPaste.ToolTipText = "Вставить из буфера обмена (Ctrl+V)";
            btnPaste.Click += PasteMenuItem_Click;

            toolStrip.Items.Add(btnCut);
            toolStrip.Items.Add(btnCopy);
            toolStrip.Items.Add(btnPaste);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Группа "Форматирование"
            btnBold = new ToolStripButton();
            btnBold.Text = "B";
            btnBold.Font = new Font(btnBold.Font, FontStyle.Bold);
            btnBold.ToolTipText = "Полужирный (Ctrl+B)";
            btnBold.Click += (s, e) => formatController.ToggleBold();

            btnItalic = new ToolStripButton();
            btnItalic.Text = "I";
            btnItalic.Font = new Font(btnItalic.Font, FontStyle.Italic);
            btnItalic.ToolTipText = "Курсив (Ctrl+I)";
            btnItalic.Click += (s, e) => formatController.ToggleItalic();

            btnUnderline = new ToolStripButton();
            btnUnderline.Text = "U";
            btnUnderline.Font = new Font(btnUnderline.Font, FontStyle.Underline);
            btnUnderline.ToolTipText = "Подчеркнутый (Ctrl+U)";
            btnUnderline.Click += (s, e) => formatController.ToggleUnderline();

            toolStrip.Items.Add(btnBold);
            toolStrip.Items.Add(btnItalic);
            toolStrip.Items.Add(btnUnderline);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Выбор шрифта
            cmbFonts = new ToolStripComboBox();
            cmbFonts.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFonts.Width = 150;

            // Добавляем популярные шрифты
            string[] popularFonts = new string[] {
                "Arial", "Arial Black", "Calibri", "Cambria", "Comic Sans MS",
                "Consolas", "Courier New", "Georgia", "Impact", "Lucida Console",
                "Lucida Sans Unicode", "Microsoft Sans Serif", "Palatino Linotype",
                "Segoe UI", "Tahoma", "Times New Roman", "Trebuchet MS", "Verdana"
            };

            foreach (string fontName in popularFonts)
            {
                // Проверяем, существует ли шрифт в системе
                if (FontFamily.Families.Any(f => f.Name == fontName))
                {
                    cmbFonts.Items.Add(fontName);
                }
            }

            // Если шрифт из настроек есть в системе, но не в списке популярных - добавляем его
            if (!cmbFonts.Items.Contains(settings.FontName) && 
                FontFamily.Families.Any(f => f.Name == settings.FontName))
            {
                cmbFonts.Items.Add(settings.FontName);
            }

            cmbFonts.SelectedItem = settings.FontName;
            cmbFonts.SelectedIndexChanged += (s, e) => {
                if (cmbFonts.SelectedItem != null)
                    formatController.SetFontFamily(cmbFonts.SelectedItem.ToString());
            };

            // Размер шрифта
            cmbSize = new ToolStripComboBox();
            cmbSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSize.Width = 60;
            cmbSize.Items.AddRange(new object[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 });
            cmbSize.Text = settings.FontSize.ToString();
            cmbSize.SelectedIndexChanged += (s, e) => {
                if (cmbSize.SelectedItem != null && float.TryParse(cmbSize.SelectedItem.ToString(), out float size))
                    formatController.SetFontSize(size);
            };

            toolStrip.Items.Add(new ToolStripLabel("Шрифт:"));
            toolStrip.Items.Add(cmbFonts);
            toolStrip.Items.Add(new ToolStripLabel("Размер:"));
            toolStrip.Items.Add(cmbSize);
            toolStrip.Items.Add(cmbSize);

            this.Controls.Add(toolStrip);
        }

        private void CreateStatusStrip()
        {
            statusStrip = new StatusStrip();

            lblCursorPosition = new ToolStripStatusLabel();
            lblCursorPosition.Text = "Строка 1, Столбец 1";
            lblCursorPosition.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblCursorPosition.AutoSize = true;

            lblCharCount = new ToolStripStatusLabel();
            lblCharCount.Text = "Символов: 0";
            lblCharCount.BorderSides = ToolStripStatusLabelBorderSides.Right;

            lblWordCount = new ToolStripStatusLabel();
            lblWordCount.Text = "Слов: 0";
            lblWordCount.BorderSides = ToolStripStatusLabelBorderSides.Right;

            lblModified = new ToolStripStatusLabel();
            lblModified.Text = "✎";
            lblModified.Visible = false;
            lblModified.BorderSides = ToolStripStatusLabelBorderSides.Right;

            lblCapsLock = new ToolStripStatusLabel("CAPS");
            lblCapsLock.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblCapsLock.Enabled = Control.IsKeyLocked(Keys.CapsLock);

            lblNumLock = new ToolStripStatusLabel("NUM");
            lblNumLock.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblNumLock.Enabled = Control.IsKeyLocked(Keys.NumLock);

            statusStrip.Items.AddRange(new ToolStripItem[] {
                lblCursorPosition, lblCharCount, lblWordCount,
                lblModified, lblCapsLock, lblNumLock
            });

            this.Controls.Add(statusStrip);

            // Таймер для обновления состояния клавиш
            Timer timer = new Timer();
            timer.Interval = 100;
            timer.Tick += (s, e) => {
                lblCapsLock.Enabled = Control.IsKeyLocked(Keys.CapsLock);
                lblNumLock.Enabled = Control.IsKeyLocked(Keys.NumLock);
            };
            timer.Start();
        }

        // === Обработчики событий меню "Файл" ===
        private async void NewMenuItem_Click(object sender, EventArgs e)
        {
            if (await fileController.NewFile())
            {
                UpdateTitle();
                UpdateStatusBar();
            }
        }

        private async void OpenMenuItem_Click(object sender, EventArgs e)
        {
            if (await fileController.OpenFile())
            {
                UpdateTitle();
                UpdateStatusBar();
                UpdateRecentFilesMenu();
            }
        }

        private async void SaveMenuItem_Click(object sender, EventArgs e)
        {
            if (await fileController.SaveFile())
            {
                UpdateTitle();
                UpdateRecentFilesMenu();
            }
        }

        private async void SaveAsMenuItem_Click(object sender, EventArgs e)
        {
            if (await fileController.SaveFileAs())
            {
                UpdateTitle();
                UpdateRecentFilesMenu();
            }
        }

        private void PrintMenuItem_Click(object sender, EventArgs e)
        {
            fileController.Print();
        }

        private void PrintPreviewMenuItem_Click(object sender, EventArgs e)
        {
            fileController.ShowPrintPreview();
        }

        private void ExitMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void OpenRecentFile_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            string filePath = item.Tag.ToString();

            if (await fileController.CheckSaveChanges())
            {
                if (await fileController.LoadFile(filePath))
                {
                    UpdateTitle();
                    UpdateStatusBar();
                }
            }
        }

        // === Обработчики событий меню "Правка" ===
        private void UndoMenuItem_Click(object sender, EventArgs e)
        {
            editController.Undo();
        }

        private void RedoMenuItem_Click(object sender, EventArgs e)
        {
            editController.Redo();
        }

        private void CutMenuItem_Click(object sender, EventArgs e)
        {
            editController.Cut();
        }

        private void CopyMenuItem_Click(object sender, EventArgs e)
        {
            editController.Copy();
        }

        private void PasteMenuItem_Click(object sender, EventArgs e)
        {
            editController.Paste();
        }

        private void DeleteMenuItem_Click(object sender, EventArgs e)
        {
            editController.Delete();
        }

        private void SelectAllMenuItem_Click(object sender, EventArgs e)
        {
            editController.SelectAll();
        }

        private void FindMenuItem_Click(object sender, EventArgs e)
        {
            using (FindForm findForm = new FindForm(editController))
            {
                findForm.ShowDialog();
            }
        }

        private void ReplaceMenuItem_Click(object sender, EventArgs e)
        {
            using (ReplaceForm replaceForm = new ReplaceForm(editController))
            {
                replaceForm.ShowDialog();
            }
        }

        // === Обработчики событий меню "Формат" ===
        private void FontMenuItem_Click(object sender, EventArgs e)
        {
            formatController.ShowFontDialog();
        }

        private void TextColorMenuItem_Click(object sender, EventArgs e)
        {
            formatController.ShowColorDialog(forText: true);
        }

        private void BackColorMenuItem_Click(object sender, EventArgs e)
        {
            formatController.ShowColorDialog(forText: false);
        }

        private void WordWrapMenuItem_Click(object sender, EventArgs e)
        {
            settings.WordWrap = wordWrapMenuItem.Checked;
            richTextBox.WordWrap = settings.WordWrap;
        }

        // === Обработчики событий меню "Справка" ===
        private void HelpMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Текстовый редактор версия 1.0\n\n" +
                "Горячие клавиши:\n" +
                "Ctrl+N - Создать\n" +
                "Ctrl+O - Открыть\n" +
                "Ctrl+S - Сохранить\n" +
                "Ctrl+P - Печать\n" +
                "Ctrl+Z - Отменить\n" +
                "Ctrl+Y - Повторить\n" +
                "Ctrl+X - Вырезать\n" +
                "Ctrl+C - Копировать\n" +
                "Ctrl+V - Вставить\n" +
                "Ctrl+A - Выделить всё\n" +
                "Ctrl+F - Найти\n" +
                "Ctrl+H - Заменить\n" +
                "F1 - Помощь",
                "Помощь",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void AboutMenuItem_Click(object sender, EventArgs e)
        {
            using (AboutForm aboutForm = new AboutForm())
            {
                aboutForm.ShowDialog();
            }
        }

        // === Обработчики событий RichTextBox ===
        private void RichTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!currentDocument.IsModified)
            {
                currentDocument.MarkAsModified();
                UpdateTitle();
            }

            UpdateStatusBar();
        }

        private void RichTextBox_SelectionChanged(object sender, EventArgs e)
        {
            int line = richTextBox.GetLineFromCharIndex(richTextBox.SelectionStart);
            int column = richTextBox.SelectionStart - richTextBox.GetFirstCharIndexFromLine(line) + 1;
            lblCursorPosition.Text = $"Строка {line + 1}, Столбец {column}";

            UpdateFormatButtons();
        }

        private void RichTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                richTextBox.SelectedText = "    ";
                e.SuppressKeyPress = true;
            }
        }

        private void RichTextBox_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(e.LinkText);
            }
            catch
            {
                MessageBox.Show($"Не удалось открыть ссылку: {e.LinkText}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // === Вспомогательные методы ===
        private void UpdateTitle()
        {
            string title = "Текстовый редактор";

            if (!string.IsNullOrEmpty(currentDocument.FileName))
            {
                title = $"{currentDocument.FileName} - {title}";
            }

            if (currentDocument.IsModified)
            {
                title = "*" + title;
                lblModified.Visible = true;
            }
            else
            {
                lblModified.Visible = false;
            }

            this.Text = title;
        }

        private void UpdateStatusBar()
        {
            int charCount = richTextBox.Text.Length;
            lblCharCount.Text = $"Символов: {charCount:N0}";

            int wordCount = richTextBox.Text.Split(new[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries).Length;
            lblWordCount.Text = $"Слов: {wordCount:N0}";
        }

        private void UpdateFormatButtons()
        {
            if (richTextBox.SelectionFont != null)
            {
                Font font = richTextBox.SelectionFont;

                btnBold.Checked = font.Bold;
                btnItalic.Checked = font.Italic;
                btnUnderline.Checked = font.Underline;

                cmbFonts.Text = font.FontFamily.Name;
                cmbSize.Text = font.Size.ToString();
            }
        }

        private void UpdateRecentFilesMenu()
        {
            recentFilesMenu.DropDownItems.Clear();

            if (settings.RecentFiles.Count == 0)
            {
                recentFilesMenu.DropDownItems.Add("(нет файлов)").Enabled = false;
            }
            else
            {
                foreach (string file in settings.RecentFiles)
                {
                    ToolStripMenuItem item = new ToolStripMenuItem(file);
                    item.Tag = file;
                    item.Click += OpenRecentFile_Click;
                    recentFilesMenu.DropDownItems.Add(item);
                }

                recentFilesMenu.DropDownItems.Add(new ToolStripSeparator());

                ToolStripMenuItem clearItem = new ToolStripMenuItem("Очистить список");
                clearItem.Click += (s, e) => {
                    settings.RecentFiles.Clear();
                    UpdateRecentFilesMenu();
                };
                recentFilesMenu.DropDownItems.Add(clearItem);
            }
        }

        private void LoadSettings()
        {
            this.Size = new Size(settings.WindowWidth, settings.WindowHeight);
            if (settings.IsMaximized)
                this.WindowState = FormWindowState.Maximized;

            richTextBox.Font = new Font(settings.FontName, settings.FontSize);
            richTextBox.ForeColor = settings.TextColor;
            richTextBox.BackColor = settings.BackColor;
            richTextBox.WordWrap = settings.WordWrap;

            toolStrip.Visible = settings.ShowToolbar;
            statusStrip.Visible = settings.ShowStatusBar;

            UpdateRecentFilesMenu();
        }

        private void SaveSettings()
        {
            settings.WindowWidth = this.Width;
            settings.WindowHeight = this.Height;
            settings.IsMaximized = this.WindowState == FormWindowState.Maximized;

            settings.FontName = richTextBox.Font.Name;
            settings.FontSize = richTextBox.Font.Size;
            settings.TextColor = richTextBox.ForeColor;
            settings.BackColor = richTextBox.BackColor;

            settings.Save();
        }

        private void UpdateUI()
        {
            UpdateTitle();
            UpdateStatusBar();
            UpdateRecentFilesMenu();
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            if (!await fileController.CheckSaveChanges())
            {
                e.Cancel = true;
                return;
            }

            SaveSettings();
            base.OnFormClosing(e);
        }
    }
}
