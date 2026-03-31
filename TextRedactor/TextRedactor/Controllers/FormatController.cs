using System;
using System.Drawing;
using System.Windows.Forms;

namespace TextRedactor.Controllers
{
    public class FormatController
    {
        private RichTextBox richTextBox;

        public FormatController(RichTextBox rtb)
        {
            this.richTextBox = rtb;
        }

        public void ToggleBold()
        {
            Font currentFont = richTextBox.SelectionFont;
            if (currentFont != null)
            {
                FontStyle newStyle = currentFont.Style ^ FontStyle.Bold;
                richTextBox.SelectionFont = new Font(currentFont, newStyle);
            }
        }

        public void ToggleItalic()
        {
            Font currentFont = richTextBox.SelectionFont;
            if (currentFont != null)
            {
                FontStyle newStyle = currentFont.Style ^ FontStyle.Italic;
                richTextBox.SelectionFont = new Font(currentFont, newStyle);
            }
        }

        public void ToggleUnderline()
        {
            Font currentFont = richTextBox.SelectionFont;
            if (currentFont != null)
            {
                FontStyle newStyle = currentFont.Style ^ FontStyle.Underline;
                richTextBox.SelectionFont = new Font(currentFont, newStyle);
            }
        }

        public void SetFontFamily(string fontName)
        {
            Font currentFont = richTextBox.SelectionFont;
            if (currentFont != null)
            {
                richTextBox.SelectionFont = new Font(fontName, currentFont.Size, currentFont.Style);
            }
            else
            {
                richTextBox.Font = new Font(fontName, richTextBox.Font.Size, richTextBox.Font.Style);
            }
        }

        public void SetFontSize(float size)
        {
            Font currentFont = richTextBox.SelectionFont;
            if (currentFont != null)
            {
                richTextBox.SelectionFont = new Font(currentFont.FontFamily, size, currentFont.Style);
            }
            else
            {
                richTextBox.Font = new Font(richTextBox.Font.FontFamily, size, richTextBox.Font.Style);
            }
        }

        public void ShowFontDialog()
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.Font = richTextBox.SelectionFont ?? richTextBox.Font;
            fontDialog.Color = richTextBox.SelectionColor;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox.SelectionFont = fontDialog.Font;
                richTextBox.SelectionColor = fontDialog.Color;
            }
        }

        public void ShowColorDialog(bool forText)
        {
            ColorDialog colorDialog = new ColorDialog();
            colorDialog.Color = forText ? richTextBox.SelectionColor : richTextBox.SelectionBackColor;

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                if (forText)
                    richTextBox.SelectionColor = colorDialog.Color;
                else
                    richTextBox.SelectionBackColor = colorDialog.Color;
            }
        }

        public void ToggleWordWrap()
        {
            richTextBox.WordWrap = !richTextBox.WordWrap;
        }
    }
}
