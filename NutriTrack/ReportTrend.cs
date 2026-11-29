using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Collections.Generic;

namespace NutriTrack
{
    // Shared drawing logic for the report screen, PDF, HTML and PNG.
    internal static class ReportTrend
    {
        internal static (DateTime Date, double Value)[] Read(DataTable source)
        {
            if (source == null) return Array.Empty<(DateTime, double)>();
            return source.Rows.Cast<DataRow>()
                .Where(r => !r.IsNull("MealDate") && !r.IsNull("TotalCalories"))
                .Select(r => (Date: Convert.ToDateTime(r["MealDate"]).Date,
                              Value: Convert.ToDouble(r["TotalCalories"])))
                .OrderBy(r => r.Date).ToArray();
        }

        internal static (PointF Position, DateTime Date, double Value)[] Draw(Graphics g,
            RectangleF bounds, DateTime from, DateTime to,
            (DateTime Date, double Value)[] data, decimal goal)
        {
            if (bounds.Width < 180 || bounds.Height < 125)
                return Array.Empty<(PointF, DateTime, double)>();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var font = new Font("Segoe UI", Math.Clamp(bounds.Width / 90f, 9f, 14f));
            using var ink = new SolidBrush(Color.FromArgb(70, 86, 74));
            using var green = new SolidBrush(Color.FromArgb(52, 118, 78));
            using var grid = new Pen(Color.FromArgb(224, 232, 225));
            using var line = new Pen(green.Color, 2.4f);
            using var goalPen = new Pen(Color.FromArgb(181, 119, 46), 1.5f) { DashStyle = DashStyle.Dash };
            using var center = new StringFormat { Alignment = StringAlignment.Center };
            using var rightAlign = new StringFormat { Alignment = StringAlignment.Far };
            float left = bounds.Left + Math.Max(58, bounds.Width * 0.07f), right = bounds.Right - 42;
            float top = bounds.Top + 29, bottom = bounds.Bottom - 36;
            double max = Math.Max(500d, Math.Max((double)goal, data.Length == 0 ? 0 : data.Max(p => p.Value)));
            double step = Math.Max(250d, Math.Ceiling(max / 4 / 250) * 250);
            max = step * 4;
            double span = Math.Max(1, (to.Date - from.Date).TotalDays);
            float X(DateTime d) => left + (right - left) * (float)((d.Date - from.Date).TotalDays / span);
            float Y(double v) => bottom - (bottom - top) * (float)(v / max);
            g.DrawString("Daily total (kcal)", font, ink, left, bounds.Top + 3);
            if (goal > 0)
            {
                g.DrawString($"Goal: {goal:N0} kcal", font, ink, right, bounds.Top + 3, rightAlign);
            }
            for (int i = 0; i <= 4; i++)
            {
                double v = step * i;
                float y = Y(v);
                g.DrawLine(grid, left, y, right, y);
                g.DrawString(v.ToString("N0"), font, ink, left - 6, y - 8, rightAlign);
            }
            if (goal > 0) g.DrawLine(goalPen, left, Y((double)goal), right, Y((double)goal));
            for (int i = 0; i <= 4; i++)
            {
                var date = from.AddDays(Math.Round(span * i / 4));
                g.DrawString(date.ToString("MMM dd"), font, ink, X(date), bottom + 6, center);
            }
            var points = data.Where(p => p.Date >= from.Date && p.Date <= to.Date)
                .Select(p => (Position: new PointF(X(p.Date), Y(p.Value)), p.Date, p.Value)).ToArray();
            for (int i = 0; i < points.Length; i++)
            {
                var p = points[i];
                // Do not imply calories on unlogged days by joining across gaps.
                if (i > 0 && (p.Date - points[i - 1].Date).Days == 1)
                    g.DrawLine(line, points[i - 1].Position, p.Position);
                g.FillEllipse(green, p.Position.X - 4, p.Position.Y - 4, 8, 8);
                g.DrawEllipse(Pens.White, p.Position.X - 4, p.Position.Y - 4, 8, 8);
                if (points.Length <= 5)
                    g.DrawString(p.Value.ToString("N0"), font, ink, p.Position.X,
                        p.Position.Y < top + 17 ? p.Position.Y + 6 : p.Position.Y - 21, center);
            }
            if (points.Length == 0)
                g.DrawString("No meals logged in this period", font, ink, (left + right) / 2, (top + bottom) / 2, center);
            return points;
        }
    }
}
