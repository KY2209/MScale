using System.Drawing;
using System.Windows.Forms;

namespace SGS
{
    /// <summary>
    /// Dinh dang rieng cum "So can" o goc trai man hinh can.
    ///
    /// Kieu that va kich thuoc co that trong frmScaleOffline.Designer.cs:
    ///   lblUnit      (Label)   6,16  347 x 45  - khung nen, goc co BorderStyle.Fixed3D
    ///   lblScaleInfo (TextBox) 8,19  323 x 39  - O SO CAN, nam de len khung
    ///   label24      (Label)   "Kg" nam ngoai khung, thuoc groupBox2
    /// (label23 "So can" da bo de noi rong o so can.)
    ///
    /// Da do bang TextRenderer: Segoe UI 20 Bold cao 36 px nen vua voi o cao 39 px.
    /// Tu 22 Bold tro len (40 px) la bi cat chu.
    /// </summary>
    internal static class ScaleDisplayStyle
    {
        private static readonly Color Accent = Color.FromArgb(0x1B, 0x64, 0xD9);
        private static readonly Color FrameLine = Color.FromArgb(0xC6, 0xD3, 0xE3);

        /// <summary>
        /// Ap dung cho cum hien thi so can.
        /// Nhan Control (khong phai Label) vi o so can la TextBox.
        /// </summary>
        public static void Apply(Control frame, Control value)
        {
            if (value != null)
            {
                value.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
                value.ForeColor = Accent;

                TextBox box = value as TextBox;
                if (box != null)
                {
                    // Giu nguyen khung cua o nhap, chi doi mau chu va mau nen cho sach
                    box.BackColor = Color.White;
                }
            }

            if (frame != null)
            {
                // Thay khung lo loi Fixed3D cu bang vien mong, ve ngay trong long nhan
                // nen khong bi nhan khac che khuat.
                frame.BackColor = Color.White;
                frame.Paint += new PaintEventHandler(DrawFrameBorder);
            }
        }

        private static void DrawFrameBorder(object sender, PaintEventArgs e)
        {
            Control target = sender as Control;
            if (target == null || target.Width < 4 || target.Height < 4)
            {
                return;
            }

            using (Pen pen = new Pen(FrameLine))
            {
                e.Graphics.DrawRectangle(pen, 0, 1, target.Width - 1, target.Height - 3);
            }
        }
    }
}
