using System;
using System.Drawing;
using System.Windows.Forms;
using TextRedactor.Controllers;

namespace TextRedactor.Forms
{
    public partial class ReplaceForm : Form
    {
        private EditController editController;
        private TextBox txtFind;
        private TextBox txtReplace;
        private CheckBox chkMatchCase;
        private Button btnFindNext;
        private Button btnReplace;
        private Button btnReplaceAll;
        private Button btnCancel;

        public ReplaceForm(EditController editController)
        {
            this.editController = editController;
            InitializeComponent();
            SetupForm();
        }

        private void InitializeComponent()
        {
            this.Text = "Заменить";
            this.Size = new Size(450, 180);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void SetupForm()
        {
            // Поле поиска
            Label lblFind = new Label();
            lblFind.Text = "Найти:";
            lblFind.Location = new Point(10, 20);
            lblFind.AutoSize = true;

            txtFind = new TextBox();
            txtFind.Location = new Point(80, 17);
            txtFind.Size = new Size(200, 20);

            // Поле замены
            Label lblReplace = new Label();
            lblReplace.Text = "Заменить:";
            lblReplace.Location = new Point(10, 50);
            lblReplace.AutoSize = true;

            txtReplace = new TextBox();
            txtReplace.Location = new Point(80, 47);
            txtReplace.Size = new Size(200, 20);

            // Опции
            chkMatchCase = new CheckBox();
            chkMatchCase.Text = "Учитывать регистр";
            chkMatchCase.Location = new Point(80, 80);
            chkMatchCase.AutoSize = true;

            // Кнопки
            btnFindNext = new Button();
            btnFindNext.Text = "Найти далее";
            btnFindNext.Location = new Point(300, 15);
            btnFindNext.Size = new Size(120, 25);
            btnFindNext.Click += BtnFindNext_Click;

            btnReplace = new Button();
            btnReplace.Text = "Заменить";
            btnReplace.Location = new Point(300, 45);
            btnReplace.Size = new Size(120, 25);
            btnReplace.Click += BtnReplace_Click;

            btnReplaceAll = new Button();
            btnReplaceAll.Text = "Заменить всё";
            btnReplaceAll.Location = new Point(300, 75);
            btnReplaceAll.Size = new Size(120, 25);
            btnReplaceAll.Click += BtnReplaceAll_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(300, 105);
            btnCancel.Size = new Size(120, 25);
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblFind, txtFind, lblReplace, txtReplace,
                chkMatchCase, btnFindNext, btnReplace, btnReplaceAll, btnCancel
            });

            this.CancelButton = btnCancel;
        }

        private void BtnFindNext_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFind.Text))
            {
                editController.Find(txtFind.Text, chkMatchCase.Checked);
            }
        }

        private void BtnReplace_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFind.Text))
            {
                editController.Replace(txtFind.Text, txtReplace.Text, chkMatchCase.Checked);
            }
        }

        private void BtnReplaceAll_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFind.Text))
            {
                editController.ReplaceAll(txtFind.Text, txtReplace.Text, chkMatchCase.Checked);
            }
        }
    }
}
