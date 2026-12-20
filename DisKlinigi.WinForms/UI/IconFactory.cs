using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace DisKlinigi.WinForms.UI
{
    internal static class IconFactory
    {
        public static Bitmap Get(string kind, Color color, int size = 22)
        {
            using (Bitmap source = new Bitmap(24, 24))
            using (Graphics graphics = Graphics.FromImage(source))
            using (Pen pen = new Pen(color, 1.8f))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.Transparent);
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                Draw(kind, graphics, pen, color);

                Bitmap result = new Bitmap(size, size);
                using (Graphics target = Graphics.FromImage(result))
                {
                    target.SmoothingMode = SmoothingMode.AntiAlias;
                    target.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    target.DrawImage(source, 0, 0, size, size);
                }

                return result;
            }
        }

        private static void Draw(string kind, Graphics g, Pen pen, Color color)
        {
            switch ((kind ?? string.Empty).ToLowerInvariant())
            {
                case "patient":
                    g.DrawEllipse(pen, 8, 4, 8, 8);
                    g.DrawArc(pen, 4, 12, 16, 12, 180, 180);
                    break;

                case "service":
                    DrawTooth(g, pen);
                    break;

                case "supplier":
                    g.DrawRectangle(pen, 3, 8, 12, 10);
                    g.DrawLine(pen, 3, 12, 15, 12);
                    g.DrawLine(pen, 8, 8, 8, 12);
                    g.DrawLine(pen, 15, 11, 20, 11);
                    g.DrawLine(pen, 20, 11, 21, 15);
                    g.DrawLine(pen, 20, 15, 20, 18);
                    g.DrawEllipse(pen, 16, 16, 3, 3);
                    g.DrawEllipse(pen, 5, 16, 3, 3);
                    break;

                case "treatment":
                    g.DrawRectangle(pen, 6, 4, 12, 17);
                    g.DrawRectangle(pen, 9, 2, 6, 4);
                    g.DrawLine(pen, 9, 10, 15, 10);
                    g.DrawLine(pen, 9, 14, 15, 14);
                    g.DrawLine(pen, 9, 18, 13, 18);
                    break;

                case "appointment":
                    g.DrawRectangle(pen, 4, 6, 16, 15);
                    g.DrawLine(pen, 4, 10, 20, 10);
                    g.DrawLine(pen, 8, 3, 8, 7);
                    g.DrawLine(pen, 16, 3, 16, 7);
                    g.DrawEllipse(pen, 8, 13, 2, 2);
                    g.DrawEllipse(pen, 14, 13, 2, 2);
                    g.DrawEllipse(pen, 11, 16, 2, 2);
                    break;

                case "category":
                    GraphicsPath tag = new GraphicsPath();
                    tag.AddPolygon(new[]
                    {
                        new PointF(3, 7), new PointF(12, 7), new PointF(21, 12),
                        new PointF(12, 17), new PointF(3, 17)
                    });
                    g.DrawPath(pen, tag);
                    g.DrawEllipse(pen, 6, 10, 2, 2);
                    tag.Dispose();
                    break;

                case "report":
                    g.DrawLine(pen, 3, 20, 21, 20);
                    g.DrawLine(pen, 6, 20, 6, 13);
                    g.DrawLine(pen, 11, 20, 11, 8);
                    g.DrawLine(pen, 16, 20, 16, 11);
                    g.DrawLine(pen, 21, 20, 21, 5);
                    break;

                case "dashboard":
                    g.DrawRectangle(pen, 3, 3, 7, 7);
                    g.DrawRectangle(pen, 14, 3, 7, 7);
                    g.DrawRectangle(pen, 3, 14, 7, 7);
                    g.DrawRectangle(pen, 14, 14, 7, 7);
                    break;

                case "add":
                    g.DrawLine(pen, 12, 4, 12, 20);
                    g.DrawLine(pen, 4, 12, 20, 12);
                    break;

                case "edit":
                    g.DrawLine(pen, 4, 20, 6, 14);
                    g.DrawLine(pen, 6, 14, 17, 3);
                    g.DrawLine(pen, 17, 3, 21, 7);
                    g.DrawLine(pen, 21, 7, 10, 18);
                    g.DrawLine(pen, 10, 18, 4, 20);
                    break;

                case "delete":
                    g.DrawRectangle(pen, 6, 7, 12, 14);
                    g.DrawLine(pen, 4, 7, 20, 7);
                    g.DrawLine(pen, 9, 4, 15, 4);
                    g.DrawLine(pen, 10, 11, 10, 17);
                    g.DrawLine(pen, 14, 11, 14, 17);
                    break;

                case "refresh":
                    g.DrawArc(pen, 5, 5, 14, 14, 40, 290);
                    g.DrawLine(pen, 18, 3, 18, 8);
                    g.DrawLine(pen, 18, 8, 13, 8);
                    break;

                case "search":
                    g.DrawEllipse(pen, 4, 4, 12, 12);
                    g.DrawLine(pen, 15, 15, 21, 21);
                    break;

                case "trigger":
                    g.DrawPolygon(pen, new[]
                    {
                        new PointF(13, 2), new PointF(5, 14), new PointF(11, 14),
                        new PointF(9, 22), new PointF(19, 9), new PointF(12, 9)
                    });
                    break;

                case "close":
                    g.DrawLine(pen, 5, 5, 19, 19);
                    g.DrawLine(pen, 19, 5, 5, 19);
                    break;

                case "save":
                    g.DrawRectangle(pen, 4, 4, 16, 16);
                    g.DrawRectangle(pen, 7, 4, 10, 6);
                    g.DrawRectangle(pen, 7, 13, 10, 7);
                    break;

                case "list":
                    g.DrawLine(pen, 9, 6, 21, 6);
                    g.DrawLine(pen, 9, 12, 21, 12);
                    g.DrawLine(pen, 9, 18, 21, 18);
                    g.DrawEllipse(pen, 3, 5, 2, 2);
                    g.DrawEllipse(pen, 3, 11, 2, 2);
                    g.DrawEllipse(pen, 3, 17, 2, 2);
                    break;

                case "export":
                    g.DrawLine(pen, 12, 3, 12, 15);
                    g.DrawLine(pen, 7, 10, 12, 15);
                    g.DrawLine(pen, 17, 10, 12, 15);
                    g.DrawLine(pen, 4, 18, 4, 21);
                    g.DrawLine(pen, 4, 21, 20, 21);
                    g.DrawLine(pen, 20, 18, 20, 21);
                    break;

                case "money":
                    g.DrawEllipse(pen, 3, 3, 18, 18);
                    g.DrawLine(pen, 8, 8, 8, 16);
                    g.DrawLine(pen, 8, 8, 14, 8);
                    g.DrawLine(pen, 8, 12, 13, 12);
                    g.DrawLine(pen, 14, 8, 14, 16);
                    break;

                case "clock":
                    g.DrawEllipse(pen, 3, 3, 18, 18);
                    g.DrawLine(pen, 12, 7, 12, 12);
                    g.DrawLine(pen, 12, 12, 16, 14);
                    break;

                case "warning":
                    g.DrawPolygon(pen, new[]
                    {
                        new PointF(12, 3), new PointF(22, 21), new PointF(2, 21)
                    });
                    g.DrawLine(pen, 12, 9, 12, 15);
                    g.DrawLine(pen, 12, 18, 12, 18.1f);
                    break;

                case "login":
                    g.DrawRectangle(pen, 4, 4, 10, 16);
                    g.DrawLine(pen, 10, 12, 21, 12);
                    g.DrawLine(pen, 17, 8, 21, 12);
                    g.DrawLine(pen, 17, 16, 21, 12);
                    break;

                case "tooth":
                    DrawTooth(g, pen);
                    break;

                default:
                    g.DrawEllipse(pen, 4, 4, 16, 16);
                    break;
            }
        }

        private static void DrawTooth(Graphics g, Pen pen)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddBezier(7f, 5f, 8f, 2.5f, 11f, 2.5f, 12f, 5.5f);
            path.AddBezier(12f, 5.5f, 13f, 2.5f, 16f, 2.5f, 17f, 5f);
            path.AddBezier(17f, 5f, 18f, 9f, 15.5f, 20f, 13f, 20f);
            path.AddBezier(13f, 20f, 12.5f, 20f, 12.2f, 14f, 12f, 14f);
            path.AddBezier(12f, 14f, 11.8f, 14f, 11.5f, 20f, 11f, 20f);
            path.AddBezier(11f, 20f, 8.5f, 20f, 6f, 9f, 7f, 5f);
            path.CloseFigure();
            g.DrawPath(pen, path);
            path.Dispose();
        }
    }
}
