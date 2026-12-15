using System.Drawing;
using System.Windows.Forms;

namespace SGS
{
    /// <summary>
    /// Dinh dang luoi "Phieu can" cho de doc hon.
    ///
    /// Kich thuoc co that trong frmScaleOffline.Designer.cs:
    ///   dgvScale: 730 x 217, Dock = Fill trong grpScale
    ///   ColumnHeadersHeight = 26, RowTemplate.Height = 24, 3 dong du lieu => con thua ~119 px
    /// Nen tang chieu cao header va dong van khong sinh thanh cuon.
    /// </summary>
    internal static class ScaleGridStyle
    {
        private static readonly Color Surface = Color.White;
        private static readonly Color TextDark = Color.FromArgb(0x16, 0x24, 0x3B);
        private static readonly Color Accent = Color.FromArgb(0x1B, 0x64, 0xD9);
        private static readonly Color HeaderBack = Color.FromArgb(0xEC, 0xF2, 0xFA);
        private static readonly Color RowAlternate = Color.FromArgb(0xF7, 0xFA, 0xFD);
        private static readonly Color Line = Color.FromArgb(0xE6, 0xEC, 0xF3);

        /// <summary>
        /// Ap dung cho luoi phieu can.
        /// </summary>
        public static void Apply(DataGridView grid)
        {
            if (grid == null)
            {
                return;
            }

            // Bo khung loi Fixed3D cua kieu cu
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Surface;
            grid.GridColor = Line;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Header: nen xanh nhat, chu dam, khong dung kieu he thong
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextDark;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextDark;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Dong du lieu: nen trang, dong chan le so le
            // RowTemplate chi ap cho dong them sau, nen phai dat chieu cao cho ca dong dang co
            grid.RowTemplate.Height = 28;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            for (int i = 0; i < grid.Rows.Count; i++)
            {
                grid.Rows[i].Height = 28;
            }
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            grid.DefaultCellStyle.SelectionBackColor = Accent;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.AlternatingRowsDefaultCellStyle.BackColor = RowAlternate;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Accent;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        }
    }
}
