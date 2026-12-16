using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DisKlinigi.WinForms.UI.Controls
{
    internal sealed class ModuleCard : Panel
    {
        private readonly Label _titleLabel;
        private readonly Label _descriptionLabel;
        private readonly Label _actionLabel;
        private readonly Bitmap _watermark;
        private bool _hover;

        public event EventHandler Activate;

        public ModuleCard(string title, string description, string icon, string actionText)
        {
            BackColor = Theme.Surface;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
            Margin = new Padding(8);

            PictureBox picture = new PictureBox
            {
                Image = IconFactory.Get(icon, Theme.Primary, 42),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(42, 42),
                Location = new Point(20, 26),
                BackColor = Color.Transparent
            };

            _watermark = IconFactory.Get(icon, Color.FromArgb(226, 240, 244), 150);

            _titleLabel = Theme.Label(title, 11.5f, Theme.Text, FontStyle.Bold);
            _titleLabel.SetBounds(80, 24, 200, 24);

            _descriptionLabel = Theme.Label(description, 8.75f, Theme.Muted);
            _descriptionLabel.SetBounds(80, 50, 210, 46);

            _actionLabel = Theme.Label(
                (actionText ?? "Yönet") + "  →",
                8.75f,
                Theme.Primary,
                FontStyle.Bold);
            _actionLabel.SetBounds(80, 108, 180, 20);

            Controls.Add(picture);
            Controls.Add(_titleLabel);
            Controls.Add(_descriptionLabel);
            Controls.Add(_actionLabel);

            foreach (Control child in Controls)
            {
                AttachClick(child);
                AttachHover(child);
            }

            AttachClick(this);
            AttachHover(this);

            Resize += delegate { LayoutChildren(); };
            Paint += PaintBorder;

            LayoutChildren();
        }

        private void LayoutChildren()
        {
            int width = Math.Max(60, Width - 100);
            _titleLabel.Width = width;
            _descriptionLabel.Width = width;
            _actionLabel.Location = new Point(80, Math.Max(100, Height - 34));

            if (Width > 0 && Height > 0)
            {
                using (GraphicsPath path = Theme.RoundedPath(new Rectangle(0, 0, Width, Height), 12))
                {
                    Region = new Region(path);
                }
            }
        }

        private void AttachClick(Control control)
        {
            control.Click += delegate
            {
                if (Activate != null)
                {
                    Activate(this, EventArgs.Empty);
                }
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _watermark != null)
            {
                _watermark.Dispose();
            }

            base.Dispose(disposing);
        }

        private void AttachHover(Control control)
        {
            control.MouseEnter += delegate
            {
                _hover = true;
                BackColor = Color.FromArgb(248, 251, 253);
                Invalidate();
            };

            control.MouseLeave += delegate
            {
                if (!ClientRectangle.Contains(PointToClient(Cursor.Position)))
                {
                    _hover = false;
                    BackColor = Theme.Surface;
                    Invalidate();
                }
            };
        }

        private void PaintBorder(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (_watermark != null)
            {
                e.Graphics.DrawImage(
                    _watermark,
                    new Rectangle(Width - 162, Height - 162, 150, 150));
            }

            using (Pen separator = new Pen(Theme.Border))
            {
                e.Graphics.DrawLine(separator, 20, Height - 46, Width - 20, Height - 46);
            }

            Color color = _hover ? Theme.Primary : Theme.Border;

            using (GraphicsPath path = Theme.RoundedPath(
                new Rectangle(0, 0, Width - 1, Height - 1), 12))
            using (Pen pen = new Pen(color, _hover ? 1.6f : 1f))
            {
                e.Graphics.DrawPath(pen, path);
            }

            if (_hover)
            {
                using (SolidBrush brush = new SolidBrush(Theme.Primary))
                {
                    e.Graphics.FillRectangle(brush, 0, 24, 4, Height - 48);
                }
            }
        }
    }
}
