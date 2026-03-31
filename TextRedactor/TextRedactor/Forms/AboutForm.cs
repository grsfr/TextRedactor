using System;
using System.Drawing;
using System.Windows.Forms;

namespace TextRedactor.Forms
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void InitializeComponent()
        {
            this.Text = "О программе";
            this.Size = new Size(400, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void SetupForm()
        {
            // Логотип
            PictureBox logo = new PictureBox();
            logo.Size = new Size(64, 64);
            logo.Location = new Point(20, 20);
            logo.Image = SystemIcons.Application.ToBitmap();
            logo.SizeMode = PictureBoxSizeMode.Zoom;

            // Название
            Label lblTitle = new Label();
            lblTitle.Text = "Текстовый редактор";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.Location = new Point(100, 20);
            lblTitle.AutoSize = true;

            // Версия
            Label lblVersion = new Label();
            lblVersion.Text = "Версия 1.0.0";
            lblVersion.Location = new Point(100, 50);
            lblVersion.AutoSize = true;

            // Описание
            Label lblDescription = new Label();
            lblDescription.Text = "Простой текстовый редактор на Windows Forms\n" +
                                 "Разработан для изучения C# и WinForms\n\n" +
                                 "© 2026 Все права защищены";
            lblDescription.Location = new Point(20, 100);
            lblDescription.Size = new Size(350, 100);
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;

            // Кнопка OK
            Button btnOK = new Button();
            btnOK.Text = "OK";
            btnOK.Size = new Size(80, 30);
            btnOK.Location = new Point(160, 220);
            btnOK.DialogResult = DialogResult.OK;

            this.Controls.AddRange(new Control[] {
                logo, lblTitle, lblVersion, lblDescription, btnOK
            });

            this.AcceptButton = btnOK;
        }
    }
}
