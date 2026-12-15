using System.Drawing;
using System.Windows.Forms;

namespace SGS
{
    /// <summary>
    /// Phan cap mau cho cac nut tren man hinh can.
    ///
    /// Chia 3 nhom theo vai tro:
    ///   - Chinh  (Them / In phieu / Thanh toan) : nen xanh dam, chu trang
    ///   - Phu    (Can lan 1-2 / Luu / Xoa / Dong / Mo ket noi) : nen xam nhat
    ///   - Icon   (kinh lup, them nhanh, huy...) : nen trang, khong vien, chi doi mau khi hover
    ///
    /// Luu y: 8 nut chi co icon (btnScaleCancel, btnGetLicensePlate, btnSearchVihecle,
    /// btnSearchPartner, btnAddItems1, btnAddItems2, btnAddVehicle, btnSearch) KHONG duoc
    /// to nen dam, neu khong se lam mat icon.
    ///
    /// Da do bang TextRenderer: o co nut hien tai (75-149 px) thi chu phai la
    /// Segoe UI 9 Bold moi vua; 9.5 Bold lam tran "Them [F4]", "Can lan 1",
    /// "Luu thong tin phieu can".
    /// </summary>
    internal static class ScaleButtonStyle
    {
        private static readonly Color PrimaryBack = Color.FromArgb(0x1B, 0x64, 0xD9);
        private static readonly Color PrimaryHover = Color.FromArgb(0x14, 0x4C, 0xB0);
        private static readonly Color PrimaryDown = Color.FromArgb(0x10, 0x3E, 0x94);
        private static readonly Color SecondaryBack = Color.FromArgb(0xE7, 0xED, 0xF5);
        private static readonly Color SecondaryBorder = Color.FromArgb(0xCB, 0xD6, 0xE4);
        private static readonly Color SecondaryHover = Color.FromArgb(0xDA, 0xE3, 0xEF);
        private static readonly Color SecondaryDown = Color.FromArgb(0xCC, 0xD8, 0xE8);
        private static readonly Color NeutralBack = Color.White;
        private static readonly Color NeutralBorder = Color.FromArgb(0xC6, 0xD3, 0xE3);
        private static readonly Color NeutralHover = Color.FromArgb(0xF1, 0xF5, 0xFA);
        private static readonly Color IconHover = Color.FromArgb(0xEC, 0xF2, 0xFA);
        private static readonly Color IconDown = Color.FromArgb(0xDD, 0xE7, 0xF4);
        private static readonly Color TextOnPrimary = Color.White;
        private static readonly Color TextOnLight = Color.FromArgb(0x16, 0x24, 0x3B);

        private static readonly Font ButtonBold = new Font("Segoe UI", 9F, FontStyle.Bold);

        /// <summary>
        /// Ap dung cho toan bo nut tren form.
        /// </summary>
        public static void Apply(Control root)
        {
            if (root == null)
            {
                return;
            }
            StyleButtons(root);
        }

        private static void StyleButtons(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                Button button = child as Button;
                if (button != null)
                {
                    Apply(button);
                }
                if (child.Controls.Count > 0)
                {
                    StyleButtons(child);
                }
            }
        }

        /// <summary>
        /// Ap dung cho 1 nut, chon nhom theo ten.
        /// </summary>
        public static void Apply(Button button)
        {
            if (button == null)
            {
                return;
            }

            // Nut chi co icon va khong co chu -> giu nen trang de khong mat icon
            bool iconOnly = button.Image != null && string.IsNullOrEmpty(button.Text);

            switch (button.Name)
            {
                case "btnAdd":
                case "btnPrint":
                case "btnPayment":
                    MakePrimary(button);
                    return;

                case "btnScale1":
                case "btnScale2":
                case "btnSaveChange":
                case "btnDel":
                case "btnClose":
                case "btnConnectCom":
                    MakeSecondary(button);
                    return;

                case "btnScaleCancel":
                case "btnGetLicensePlate":
                case "btnSearchVihecle":
                case "btnSearchPartner":
                case "btnAddItems1":
                case "btnAddItems2":
                case "btnAddVehicle":
                case "btnSearch":
                    MakeIcon(button);
                    return;

                default:
                    if (iconOnly)
                    {
                        MakeIcon(button);
                    }
                    return;
            }
        }

        /// <summary>
        /// Nhom chinh: nen xanh dam, chu trang.
        /// </summary>
        private static void MakePrimary(Button button)
        {
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = PrimaryBack;
            button.ForeColor = TextOnPrimary;
            button.Font = ButtonBold;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = PrimaryHover;
            button.FlatAppearance.MouseDownBackColor = PrimaryDown;
        }

        /// <summary>
        /// Nhom phu: nen xam nhat, vien mong.
        /// </summary>
        private static void MakeSecondary(Button button)
        {
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = SecondaryBack;
            button.ForeColor = TextOnLight;
            button.Font = ButtonBold;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = SecondaryBorder;
            button.FlatAppearance.MouseOverBackColor = SecondaryHover;
            button.FlatAppearance.MouseDownBackColor = SecondaryDown;
        }

        /// <summary>
        /// Nut icon: nen trang, khong vien, chi doi mau khi hover.
        /// </summary>
        private static void MakeIcon(Button button)
        {
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = NeutralBack;
            button.ForeColor = TextOnLight;
            button.Font = ButtonBold;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.BorderColor = NeutralBorder;
            button.FlatAppearance.MouseOverBackColor = IconHover;
            button.FlatAppearance.MouseDownBackColor = IconDown;
        }
    }
}
