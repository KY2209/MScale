using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace SGS
{
    /// <summary>
    /// Bat/tat trang thai noi bat cho khung xem truoc camera.
    ///
    /// RANG BUOC QUAN TRONG: SDK camera (Dahua/Hikvision) ve hinh TRUC TIEP vao handle
    /// cua PictureBox, nen KHONG the ve vien len chinh PictureBox do (se bi SDK ghi de).
    /// Cach lam o day: dat mot control con phu len PictureBox, nhung cat no thanh hinh
    /// KHUNG (Region rong ruot), nen chi 3 px vien ngoai cung bi ve de, phan giua
    /// khong bi che - hinh camera van hien binh thuong.
    ///
    /// Khi chua co hinh: hien anh "khong co tin hieu" (nen toi + bieu tuong camera + chu).
    /// Anh bieu tuong lay tu Images\NoImg.png cua du an va duoc to sang de nhin thay
    /// tren nen toi (file goc la net den).
    /// </summary>
    internal static class ScaleCameraHighlight
    {
        private const int BorderWidth = 3;

        /// <summary>
        /// The color of the border when the camera is connected.
        /// </summary>
      //  private static readonly Color ConnectedBorder = Color.FromArgb(0x1B, 0x64, 0xD9);
        private static readonly Color ConnectedBorder = Color.FromArgb(0x25, 0x63, 0xEB);
        private static readonly Color PreviewBackground = Color.FromArgb(0x1B, 0x21, 0x2B);
        private static readonly Color GlyphColor = Color.FromArgb(0x60, 0x70, 0x88);
        private static readonly Color TextColor = Color.FromArgb(0x9F, 0xB0, 0xC6);

        private static readonly Dictionary<Size, Image> placeholderCache = new Dictionary<Size, Image>();
        private static Image glyphImage;
        private static bool glyphLoaded;

        /// <summary>
        /// connected = true  : dang co hinh -> vien xanh noi bat
        /// connected = false : khong co hinh -> hien anh "khong co tin hieu"
        /// </summary>
        public static void SetConnected(PictureBox preview, bool connected)
        {
            if (preview == null)
            {
                return;
            }

            CameraBorder border = EnsureBorder(preview);
            preview.BackColor = PreviewBackground;

            if (connected)
            {
                // Tra khung cho SDK ve hinh
                preview.Image = null;
                border.Visible = true;
                border.UpdateRing();
                border.BringToFront();
            }
            else
            {
                border.Visible = false;
                preview.Image = GetPlaceholder(preview.Size);
            }
        }

        private static CameraBorder FindBorder(PictureBox preview)
        {
            foreach (Control child in preview.Controls)
            {
                CameraBorder border = child as CameraBorder;
                if (border != null)
                {
                    return border;
                }
            }
            return null;
        }

        private static CameraBorder EnsureBorder(PictureBox preview)
        {
            CameraBorder border = FindBorder(preview);
            if (border != null)
            {
                return border;
            }

            border = new CameraBorder();
            border.BackColor = ConnectedBorder;
            preview.Controls.Add(border);
            return border;
        }

        private static Image GetPlaceholder(Size size)
        {
            Size key = new Size(Math.Max(32, size.Width), Math.Max(32, size.Height));
            Image cached;
            if (placeholderCache.TryGetValue(key, out cached))
            {
                return cached;
            }

            Image built = BuildPlaceholder(key);
            placeholderCache[key] = built;
            return built;
        }

        private static Image BuildPlaceholder(Size size)
        {
            Bitmap bitmap = new Bitmap(size.Width, size.Height);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(PreviewBackground);

                // Bieu tuong camera, to sang de noi tren nen toi
                Image glyph = GetGlyph();
                if (glyph != null)
                {
                    int glyphHeight = (int)(size.Height * 0.40);
                    int glyphWidth = (int)((double)glyph.Width / glyph.Height * glyphHeight);
                    if (glyphWidth > size.Width * 0.70)
                    {
                        glyphWidth = (int)(size.Width * 0.70);
                        glyphHeight = (int)((double)glyph.Height / glyph.Width * glyphWidth);
                    }
                    Rectangle dest = new Rectangle(
                        (size.Width - glyphWidth) / 2,
                        (int)(size.Height * 0.18),
                        glyphWidth,
                        glyphHeight);

                    using (ImageAttributes attributes = new ImageAttributes())
                    {
                        attributes.SetColorMatrix(TintMatrix(GlyphColor));
                        g.DrawImage(glyph, dest, 0, 0, glyph.Width, glyph.Height, GraphicsUnit.Pixel, attributes);
                    }
                }

                // Dong chu trang thai
                using (Font font = new Font("Segoe UI", 9F, FontStyle.Regular))
                using (SolidBrush brush = new SolidBrush(TextColor))
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    RectangleF textRect = new RectangleF(0, size.Height * 0.64f, size.Width, size.Height * 0.22f);
                    g.DrawString("Không có tín hiệu", font, brush, textRect, format);
                }
            }
            return bitmap;
        }

        /// <summary>
        /// To lai mau cho anh net den: giu nguyen do dam (alpha), thay mau bang mau cho truoc.
        /// </summary>
        private static ColorMatrix TintMatrix(Color color)
        {
            return new ColorMatrix(new float[][]
            {
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { color.R / 255f, color.G / 255f, color.B / 255f, 0, 1 }
            });
        }

        private static Image GetGlyph()
        {
            if (glyphLoaded)
            {
                return glyphImage;
            }
            glyphLoaded = true;

            try
            {
                string path = Path.Combine(Application.StartupPath, "Images", "NoImg.png");
                if (!File.Exists(path))
                {
                    return null;
                }
                // Doc qua MemoryStream de khong khoa file
                byte[] data = File.ReadAllBytes(path);
                using (MemoryStream stream = new MemoryStream(data))
                {
                    using (Image decoded = Image.FromStream(stream))
                    {
                        glyphImage = new Bitmap(decoded);
                    }
                }
            }
            catch (Exception ex)
            {
                LogCommon.LogFileUtil.Write("Không đọc được ảnh NoImg.png cho camera: " + ex.Message);
            }
            return glyphImage;
        }

        /// <summary>
        /// Control ve vien: Region la hinh khung nen khong che phan giua.
        /// </summary>
        private sealed class CameraBorder : Control
        {
            public CameraBorder()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint
                       | ControlStyles.OptimizedDoubleBuffer
                       | ControlStyles.UserPaint
                       | ControlStyles.ResizeRedraw, true);
                Dock = DockStyle.Fill;
                Enabled = false;      // khong chan chuot cua khung camera
                Visible = false;
            }

            protected override void OnResize(EventArgs e)
            {
                base.OnResize(e);
                UpdateRing();
            }

            // Phai tao lai vung khi control duoc hien hoac tao handle: neu khong, lan dau
            // bat noi bat ma Region chua co thi khung se phu kin ca hinh camera.
            protected override void OnVisibleChanged(EventArgs e)
            {
                base.OnVisibleChanged(e);
                if (Visible)
                {
                    UpdateRing();
                }
            }

            protected override void OnHandleCreated(EventArgs e)
            {
                base.OnHandleCreated(e);
                UpdateRing();
            }

            /// <summary>
            /// Tao vung hinh khung: loai bo phan giua de khong che hinh camera.
            /// </summary>
            public void UpdateRing()
            {
                if (Width <= BorderWidth * 2 || Height <= BorderWidth * 2)
                {
                    return;
                }

                // Tao vung hinh khung bang cach loai bo phan giua (chac chan hon dung GraphicsPath)
                Region ring = new Region(new Rectangle(0, 0, Width, Height));
                ring.Exclude(new Rectangle(BorderWidth, BorderWidth,
                    Width - BorderWidth * 2, Height - BorderWidth * 2));

                Region old = Region;
                Region = ring;
                if (old != null)
                {
                    old.Dispose();
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(BackColor);
            }
        }
    }
}
