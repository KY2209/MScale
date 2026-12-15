using System.Drawing;

namespace SGS
{
    /// <summary>
    /// Bang mau va kich thuoc dung chung cho giao dien hien dai cua form dang nhap.
    /// </summary>
    internal static class ModernTheme
    {
        // Mau chu
        public static readonly Color TextDark = Color.FromArgb(0x16, 0x24, 0x3B);
        public static readonly Color TextMuted = Color.FromArgb(0x6B, 0x7A, 0x93);
        public static readonly Color TextPlaceholder = Color.FromArgb(0xA9, 0xB4, 0xC4);

        // Mau chinh (xanh)
        public static readonly Color Primary = Color.FromArgb(0x1B, 0x64, 0xD9);
        public static readonly Color PrimaryDark = Color.FromArgb(0x14, 0x4C, 0xB0);
        public static readonly Color HoverPrimary = Color.FromArgb(0x2B, 0x79, 0xE6);
        public static readonly Color HoverPrimaryDark = Color.FromArgb(0x1B, 0x5C, 0xC4);
        public static readonly Color Border = Color.FromArgb(0xDD, 0xE4, 0xEE);
        public static readonly Color PageBackground = Color.FromArgb(0xF4, 0xF7, 0xFB);
        public static readonly Color Danger = Color.FromArgb(0xE0, 0x3A, 0x3A);

        // Mau thuong hieu (do SGS) va panel trai
        public static readonly Color BrandRed = Color.FromArgb(0xE3, 0x1B, 0x2C);
        public static readonly Color BrandPanelFrom = Color.FromArgb(0x0C, 0x22, 0x44);
        public static readonly Color BrandPanelTo = Color.FromArgb(0x16, 0x49, 0x8C);
        public static readonly Color BrandTextSoft = Color.FromArgb(0xBF, 0xD3, 0xEE);
        public static readonly Color BrandAccent = Color.FromArgb(0x2B, 0x79, 0xE6);
    }
}
