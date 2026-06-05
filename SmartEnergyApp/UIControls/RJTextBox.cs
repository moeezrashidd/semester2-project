using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartEnergyApp.UIControls
{
    [DefaultEvent("_TextChanged")]
    public class RJTextBox : UserControl
    {
        private Color borderColor = ThemeColors.PrimaryAccent;
        private int borderSize = 2;
        private bool underlinedStyle = true;
        private TextBox textBox1;

        public RJTextBox()
        {
            textBox1 = new TextBox();
            this.SuspendLayout();
            
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Dock = DockStyle.Fill;
            textBox1.BackColor = ThemeColors.BackgroundLight;
            textBox1.ForeColor = ThemeColors.TextMain;
            textBox1.Font = new Font("Segoe UI", 10.5F);
            textBox1.TextChanged += new EventHandler(textBox1_TextChanged);
            
            this.Controls.Add(textBox1);
            this.Name = "RJTextBox";
            this.Size = new Size(250, 30);
            this.BackColor = ThemeColors.BackgroundLight;
            this.ForeColor = ThemeColors.TextMain;
            this.Padding = new Padding(10, 7, 10, 7);
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        public event EventHandler _TextChanged;

        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; this.Invalidate(); }
        }

        public int BorderSize
        {
            get { return borderSize; }
            set { borderSize = value; this.Invalidate(); }
        }

        public bool UnderlinedStyle
        {
            get { return underlinedStyle; }
            set { underlinedStyle = value; this.Invalidate(); }
        }

        public bool PasswordChar
        {
            get { return textBox1.UseSystemPasswordChar; }
            set { textBox1.UseSystemPasswordChar = value; }
        }

        public override string Text
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (_TextChanged != null)
                _TextChanged.Invoke(sender, e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graph = e.Graphics;

            using (Pen penBorder = new Pen(borderColor, borderSize))
            {
                penBorder.Alignment = PenAlignment.Inset;
                if (underlinedStyle) 
                {
                    graph.DrawLine(penBorder, 0, this.Height - 1, this.Width, this.Height - 1);
                }
                else
                {
                    graph.DrawRectangle(penBorder, 0, 0, this.Width - 0.5F, this.Height - 0.5F);
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.DesignMode)
                UpdateControlHeight();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UpdateControlHeight();
        }

        private void UpdateControlHeight()
        {
            if (textBox1.Multiline == false)
            {
                int txtHeight = TextRenderer.MeasureText("Text", this.Font).Height + 1;
                textBox1.Multiline = true;
                textBox1.MinimumSize = new Size(0, txtHeight);
                textBox1.Multiline = false;

                this.Height = textBox1.Height + this.Padding.Top + this.Padding.Bottom;
            }
        }
    }
}
