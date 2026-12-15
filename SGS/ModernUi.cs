using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SGS
{
    /// <summary>
    /// Tien ich dung chung cho giao dien hien dai (bo goc, gradient, font).
    /// </summary>
    internal static class ModernUi
    {
        /// <summary>
        /// Tao duong bao hinh chu nhat bo goc, toa do tuyet doi theo rect.
        /// </summary>
        public static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.FillMode = FillMode.Winding;
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                return path;
            }
            int max = Math.Min(rect.Width, rect.Height) / 2;
            if (radius > max)
            {
                radius = max;
            }
            if (radius <= 1)
            {
                path.AddRectangle(rect);
                return path;
            }
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Tao co gradient cheo 135 do, khong bao gio nem loi.
        /// </summary>
        public static Brush DiagonalGradient(Rectangle rect, Color from, Color to)
        {
            try
            {
                if (rect.Width > 0 && rect.Height > 0)
                {
                    return new LinearGradientBrush(rect, from, to, 135f);
                }
            }
            catch
            {
            }
            return new SolidBrush(from);
        }

        /// <summary>
        /// Tra ve font theo ten neu may co, nguoc lai dung font du phong.
        /// </summary>
        public static Font PickFont(string family, float size, FontStyle style, string fallback)
        {
            try
            {
                Font test = new Font(family, size, style);
                if (string.Equals(test.FontFamily.Name, family, StringComparison.OrdinalIgnoreCase))
                {
                    return test;
                }
                test.Dispose();
            }
            catch
            {
            }
            try
            {
                return new Font(fallback, size, style);
            }
            catch
            {
            }
            return new Font(FontFamily.GenericSansSerif, size, style);
        }

        /// <summary>
        /// Kiem tra font co ve duoc chuoi hay khong (dung cho ky tu che mat khau).
        /// </summary>
        public static bool CanRender(Font font, string text)
        {
            if (font == null || string.IsNullOrEmpty(text))
            {
                return false;
            }
            try
            {
                return font.FontFamily.IsStyleAvailable(font.Style);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Cho phep keo cua so khong vien bang chuot trai.
        /// </summary>
        public static void DragMove(Control control)
        {
            if (control == null)
            {
                return;
            }
            try
            {
                ReleaseCapture();
                SendMessage(control.FindForm() == null ? control.Handle : control.FindForm().Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
            }
            catch
            {
            }
        }

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    }

    /// <summary>
    /// TextBox phang, bo goc, co vien, placeholder va dau nhay tu ve.
    /// </summary>
    internal sealed class ModernTextBox : Control
    {
        private readonly Timer caretTimer;
        private string placeholder = string.Empty;
        private int caretIndex;
        private bool caretVisible;

        public ModernTextBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, false);
            TabStop = true;
            BackColor = Color.White;
            ForeColor = ModernTheme.TextDark;
            BorderColor = ModernTheme.Border;
            AccentColor = ModernTheme.Primary;
            PlaceholderColor = ModernTheme.TextPlaceholder;
            Radius = 8;
            Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
            caretTimer = new Timer();
            caretTimer.Interval = 500;
            caretTimer.Tick += this.caretTimer_Tick;
        }

        public string PlaceholderText
        {
            get { return placeholder; }
            set { placeholder = value == null ? string.Empty : value; Invalidate(); }
        }

        public char PasswordChar { get; set; }

        public Color BorderColor { get; set; }

        public Color AccentColor { get; set; }

        public Color PlaceholderColor { get; set; }

        public int Radius { get; set; }

        public HorizontalAlignment TextAlignment { get; set; }

        protected override void Dispose(bool disposing)
        {
            if (disposing && caretTimer != null)
            {
                caretTimer.Stop();
                caretTimer.Dispose();
            }
            base.Dispose(disposing);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if ((keyData & Keys.KeyCode) == Keys.Enter)
            {
                return true;
            }
            return base.IsInputKey(keyData);
        }

        protected override bool IsInputChar(char charCode)
        {
            return true;
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            caretIndex = Text == null ? 0 : Text.Length;
            caretVisible = true;
            caretTimer.Start();
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            caretTimer.Stop();
            caretVisible = false;
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            if (caretIndex > (Text == null ? 0 : Text.Length))
            {
                caretIndex = Text == null ? 0 : Text.Length;
            }
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) && e.KeyChar != '\b' && e.KeyChar != (char)27)
            {
                base.OnKeyPress(e);
                return;
            }

            if (e.KeyChar == '\b')
            {
                if (caretIndex > 0 && !string.IsNullOrEmpty(Text))
                {
                    int index = Math.Min(caretIndex, Text.Length) - 1;
                    string value = Text.Remove(index, 1);
                    caretIndex = index;
                    Text = value;
                    this.OnTextChanged(EventArgs.Empty);
                }
                e.Handled = true;
                return;
            }

            if (e.KeyChar == (char)27)
            {
                e.Handled = true;
                return;
            }

            if (!char.IsControl(e.KeyChar))
            {
                int index = Math.Min(caretIndex, Text == null ? 0 : Text.Length);
                string value = (Text == null ? string.Empty : Text).Insert(index, e.KeyChar.ToString());
                caretIndex = index + 1;
                Text = value;
                this.OnTextChanged(EventArgs.Empty);
                e.Handled = true;
                return;
            }

            base.OnKeyPress(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V && Clipboard.ContainsText())
            {
                string paste = Clipboard.GetText();
                if (!string.IsNullOrEmpty(paste))
                {
                    int index = Math.Min(caretIndex, Text == null ? 0 : Text.Length);
                    string value = (Text == null ? string.Empty : Text).Insert(index, paste);
                    caretIndex = index + paste.Length;
                    Text = value;
                    this.OnTextChanged(EventArgs.Empty);
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Left)
            {
                if (caretIndex > 0)
                {
                    caretIndex--;
                    Invalidate();
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Right)
            {
                if (caretIndex < (Text == null ? 0 : Text.Length))
                {
                    caretIndex++;
                    Invalidate();
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Delete)
            {
                if (Text != null && caretIndex < Text.Length)
                {
                    string value = Text.Remove(caretIndex, 1);
                    Text = value;
                    this.OnTextChanged(EventArgs.Empty);
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Home)
            {
                caretIndex = 0;
                Invalidate();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.End)
            {
                caretIndex = Text == null ? 0 : Text.Length;
                Invalidate();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !Focused)
            {
                Focus();
            }
            base.OnMouseDown(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Invalidate();
        }

        private string GetDisplayText()
        {
            string value = Text == null ? string.Empty : Text;
            if (value.Length == 0)
            {
                return string.Empty;
            }
            if (PasswordChar != '\0')
            {
                return new string(PasswordChar, value.Length);
            }
            return value;
        }

        private void caretTimer_Tick(object sender, EventArgs e)
        {
            caretVisible = !caretVisible;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent == null ? Color.White : Parent.BackColor);

            Rectangle box = new Rectangle(0, 0, Width - 1, Height - 1);
            bool focused = Focused;
            Color border = focused ? AccentColor : BorderColor;
            int radius = Radius;

            using (GraphicsPath path = ModernUi.RoundedRect(box, radius))
            {
                using (SolidBrush fill = new SolidBrush(BackColor))
                {
                    g.FillPath(fill, path);
                }
                using (Pen pen = new Pen(border, focused ? 2f : 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            string display = GetDisplayText();
            bool showPlaceholder = display.Length == 0 && !string.IsNullOrEmpty(placeholder);
            string text = showPlaceholder ? placeholder : display;
            Color color = showPlaceholder ? PlaceholderColor : ForeColor;

            Rectangle textRect = new Rectangle(14, 0, Math.Max(0, Width - 14 - (focused ? 10 : 14)), Height);
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            if (TextAlignment == HorizontalAlignment.Center)
            {
                flags |= TextFormatFlags.HorizontalCenter;
            }
            else if (TextAlignment == HorizontalAlignment.Right)
            {
                flags |= TextFormatFlags.Right;
            }
            else
            {
                flags |= TextFormatFlags.Left;
            }

            TextRenderer.DrawText(g, text, Font, textRect, color, flags);

            if (focused && caretVisible)
            {
                string before = string.Empty;
                string value = Text == null ? string.Empty : Text;
                if (value.Length > 0 && caretIndex > 0)
                {
                    before = PasswordChar != '\0'
                        ? new string(PasswordChar, Math.Min(caretIndex, value.Length))
                        : value.Substring(0, Math.Min(caretIndex, value.Length));
                }
                int caretX = 14 + TextRenderer.MeasureText(g, before, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
                int caretY = (Height - Font.Height) / 2;
                using (Pen caretPen = new Pen(ForeColor))
                {
                    g.DrawLine(caretPen, caretX, caretY + 2, caretX, caretY + Font.Height - 2);
                }
            }
        }
    }

    /// <summary>
    /// Nut phang bo goc, co hieu ung hover va gradient.
    /// </summary>
    internal sealed class ModernButton : Button
    {
        private bool hovering;

        public ModernButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = ModernTheme.Primary;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
            Radius = 8;
            UseVisualStyleBackColor = false;
            Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            ColorFrom = ModernTheme.Primary;
            ColorTo = ModernTheme.PrimaryDark;
        }

        public Color ColorFrom { get; set; }

        public Color ColorTo { get; set; }

        public Color HoverColorFrom { get; set; }

        public Color HoverColorTo { get; set; }

        public int Radius { get; set; }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovering = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovering = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent == null ? Color.White : Parent.BackColor);

            Color from = hovering && HoverColorFrom != Color.Empty ? HoverColorFrom : ColorFrom;
            Color to = hovering && HoverColorTo != Color.Empty ? HoverColorTo : ColorTo;

            Rectangle box = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = ModernUi.RoundedRect(box, Radius))
            {
                using (Brush brush = ModernUi.DiagonalGradient(box, from, to))
                {
                    g.FillPath(brush, path);
                }
                if (hovering)
                {
                    using (SolidBrush glow = new SolidBrush(Color.FromArgb(26, Color.White)))
                    {
                        g.FillPath(glow, path);
                    }
                }
            }

            TextRenderer.DrawText(g, Text, Font, box, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }
    }

    /// <summary>
    /// Nut dong cua so khong vien: ve dau X va doi mau khi hover.
    /// </summary>
    internal sealed class CloseGlyphButton : Control
    {
        private bool hovering;

        public CloseGlyphButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            GlyphColor = ModernTheme.TextMuted;
            HoverBackColor = Color.FromArgb(0xF1, 0xF5, 0xF9);
            HoverGlyphColor = ModernTheme.Danger;
        }

        public Color GlyphColor { get; set; }

        public Color HoverGlyphColor { get; set; }

        public Color HoverBackColor { get; set; }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovering = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovering = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent == null ? Color.White : Parent.BackColor);

            Rectangle box = new Rectangle(0, 0, Width - 1, Height - 1);
            if (hovering)
            {
                using (GraphicsPath path = ModernUi.RoundedRect(box, 6))
                {
                    using (SolidBrush fill = new SolidBrush(HoverBackColor))
                    {
                        g.FillPath(fill, path);
                    }
                }
            }

            Color color = hovering ? HoverGlyphColor : GlyphColor;
            int size = 5;
            int cx = Width / 2;
            int cy = Height / 2;
            using (Pen pen = new Pen(color, 1.6f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLine(pen, cx - size, cy - size, cx + size, cy + size);
                g.DrawLine(pen, cx + size, cy - size, cx - size, cy + size);
            }
        }
    }
}
