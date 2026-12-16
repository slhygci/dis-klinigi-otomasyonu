using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DisKlinigi.WinForms.UI
{
    internal enum ButtonTone
    {
        Primary,
        Secondary,
        Danger,
        Ghost,
        Accent
    }

    internal static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(13, 116, 144);
        public static readonly Color PrimaryDark = Color.FromArgb(15, 78, 99);
        public static readonly Color PrimaryDeep = Color.FromArgb(8, 55, 72);
        public static readonly Color PrimaryLight = Color.FromArgb(224, 244, 248);
        public static readonly Color Accent = Color.FromArgb(14, 165, 233);
        public static readonly Color Background = Color.FromArgb(241, 245, 249);
        public static readonly Color Surface = Color.White;
        public static readonly Color Text = Color.FromArgb(15, 23, 42);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);
        public static readonly Color RowAlt = Color.FromArgb(248, 250, 252);

        public static Font Ui(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }

        public static Font Mono(float size)
        {
            return new Font("Consolas", size, FontStyle.Regular);
        }

        public static Color Blend(Color from, Color to, double ratio)
        {
            ratio = Math.Max(0, Math.Min(1, ratio));

            return Color.FromArgb(
                (int)(from.R + ((to.R - from.R) * ratio)),
                (int)(from.G + ((to.G - from.G) * ratio)),
                (int)(from.B + ((to.B - from.B) * ratio)));
        }

        public static Button Button(string text, string icon, ButtonTone tone, EventHandler onClick)
        {
            Color back;
            Color fore;
            int borderSize = 0;
            Color borderColor = Color.Empty;

            switch (tone)
            {
                case ButtonTone.Primary:
                    back = Primary;
                    fore = Color.White;
                    break;
                case ButtonTone.Accent:
                    back = Accent;
                    fore = Color.White;
                    break;
                case ButtonTone.Danger:
                    back = Danger;
                    fore = Color.White;
                    break;
                case ButtonTone.Ghost:
                    back = Color.Transparent;
                    fore = Color.White;
                    borderSize = 1;
                    borderColor = Color.FromArgb(120, 255, 255, 255);
                    break;
                default:
                    back = Surface;
                    fore = PrimaryDark;
                    borderSize = 1;
                    borderColor = Border;
                    break;
            }

            Button button = new Button
            {
                Text = text,
                Font = Ui(9.25f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fore,
                Height = 38,
                Cursor = Cursors.Hand,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(12, 0, 12, 0),
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = borderSize;

            if (borderSize > 0)
            {
                button.FlatAppearance.BorderColor = borderColor;
            }

            if (!string.IsNullOrEmpty(icon))
            {
                button.Image = IconFactory.Get(icon, fore, 18);
                button.ImageAlign = ContentAlignment.MiddleLeft;
            }

            if (tone == ButtonTone.Ghost)
            {
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 255, 255, 255);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 255, 255, 255);
            }
            else if (tone == ButtonTone.Secondary)
            {
                button.FlatAppearance.MouseOverBackColor = PrimaryLight;
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(203, 235, 242);
            }
            else
            {
                button.FlatAppearance.MouseOverBackColor = Blend(back, Color.Black, 0.12);
                button.FlatAppearance.MouseDownBackColor = Blend(back, Color.Black, 0.22);
            }

            if (onClick != null)
            {
                button.Click += onClick;
            }

            return button;
        }

        public static Label Label(string text, float size, Color color, FontStyle style = FontStyle.Regular)
        {
            return new Label
            {
                Text = text,
                Font = Ui(size, style),
                ForeColor = color,
                AutoSize = false,
                BackColor = Color.Transparent
            };
        }

        public static Panel Card(bool scrollable = false, int radius = 12)
        {
            Panel panel = new Panel
            {
                BackColor = Surface,
                Padding = new Padding(16)
            };

            panel.Paint += delegate(object sender, PaintEventArgs e)
            {
                Panel self = (Panel)sender;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath path = RoundedPath(
                    new Rectangle(0, 0, self.Width - 1, self.Height - 1), radius))
                using (Pen pen = new Pen(Border, 1f))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };

            if (!scrollable)
            {
                panel.Resize += delegate(object sender, EventArgs e)
                {
                    Panel self = (Panel)sender;

                    if (self.Width <= 0 || self.Height <= 0)
                    {
                        return;
                    }

                    using (GraphicsPath path = RoundedPath(
                        new Rectangle(0, 0, self.Width, self.Height), radius))
                    {
                        self.Region = new Region(path);
                    }
                };
            }

            return panel;
        }

        public static GraphicsPath RoundedPath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            if (diameter <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        public static void PaintGradient(object sender, PaintEventArgs e, Color start, Color end)
        {
            Control control = (Control)sender;

            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            using (LinearGradientBrush brush = new LinearGradientBrush(
                new Rectangle(0, 0, control.Width, control.Height),
                start,
                end,
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, 0, 0, control.Width, control.Height);
            }
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToOrderColumns = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.RowTemplate.Height = 32;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.Font = Ui(9.25f);

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = PrimaryDark;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.Font = Ui(8.75f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = PrimaryLight;
            grid.DefaultCellStyle.SelectionForeColor = PrimaryDeep;
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = PrimaryLight;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = PrimaryDeep;
        }

        public static void PaintTopBorder(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;

            using (Pen pen = new Pen(Border))
            {
                e.Graphics.DrawLine(pen, 0, 0, control.Width, 0);
            }
        }
    }
}
