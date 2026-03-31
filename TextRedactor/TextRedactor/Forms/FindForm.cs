using System;
using System.Drawing;
using System.Windows.Forms;
using TextRedactor.Controllers;

namespace TextRedactor.Forms
{
    public partial class FindForm : Form
    {
        private EditController editController;
        private TextBox txtFind;
        private CheckBox chkMatchCase;
        private Button btnFindNext;
        private Button btnCancel;

        public FindForm(EditController editController)
        {
            this.editController = editController;
            InitializeComponent();
            SetupForm();
        }

        private void InitializeComponent()
        {
            this.Text = "Найти";
            this.Size = new Size(400, 150);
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
            txtFind.Location = new Point(70, 17);
            txtFind.Size = new Size(200, 20);

            // Опции
            chkMatchCase = new CheckBox();
            chkMatchCase.Text = "Учитывать регистр";
            chkMatchCase.Location = new Point(70, 50);
            chkMatchCase.AutoSize = true;

            // Кнопки
            btnFindNext = new Button();
            btnFindNext.Text = "Найти далее";
            btnFindNext.Location = new Point(290, 15);
            btnFindNext.Size = new Size(90, 25);
            btnFindNext.Click += BtnFindNext_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(290, 45);
            btnCancel.Size = new Size(90, 25);
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblFind, txtFind, chkMatchCase, btnFindNext, btnCancel
            });

            this.AcceptButton = btnFindNext;
            this.CancelButton = btnCancel;
        }

        private void BtnFindNext_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFind.Text))
            {
                editController.Find(txtFind.Text, chkMatchCase.Checked);
            }
        }
    }
}
