using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS.Components
{
    public class GradientButton : Button
    {
        // Màu bắt đầu (bên trái) và màu kết thúc (bên phải)
        public Color ColorStart { get; set; } = Color.FromArgb(79, 70, 229); // Mặc định Tím Indigo
        public Color ColorEnd { get; set; } = Color.FromArgb(220, 38, 38);   // Mặc định Đỏ

        public GradientButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.ForeColor = Color.White;
            this.Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Tạo khung bo góc cho nút (radius = 8)
            GraphicsPath path = GetRoundedRectanglePath(this.ClientRectangle, 8);
            this.Region = new Region(path);

            // Vẽ hiệu ứng màu trộn (Gradient) theo chiều ngang
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle, ColorStart, ColorEnd, LinearGradientMode.Horizontal))
            {
                pevent.Graphics.FillPath(brush, path);
            }

            // Vẽ chữ lên trên nút và căn giữa
            TextRenderer.DrawText(pevent.Graphics, this.Text, this.Font, this.ClientRectangle, this.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
