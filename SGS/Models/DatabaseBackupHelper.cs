using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SGS.Models
{
    public class DatabaseBackupHelper
    {
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();
        private string _dbName;

        public DatabaseBackupHelper()
        {
            _dbName = this.objConfigXMLSystem.GetKey("Database");
        }

        public void BackupDatabase()
        {
            try
            {
                // Thư mục backup cùng thư mục exe
                string appPath = Application.StartupPath;
                ////string appPath = @"E:\";
                string backupDir = Path.Combine(appPath, "DataBackup");

                if (!Directory.Exists(backupDir))
                    Directory.CreateDirectory(backupDir);

                // Tên file backup
                string fileName = $"{_dbName}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                string filePath = Path.Combine(backupDir, fileName);

                // Backup database
                string sql = $@"
        BACKUP DATABASE [{_dbName}]
        TO DISK = N'{filePath}'
        WITH INIT, FORMAT";

                using (SqlConnection conn = new SqlConnection(Function_Offline.SQL_CON))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    cmd.CommandTimeout = 0; // backup lớn không timeout
                    cmd.ExecuteNonQuery();
                }

                // Chỉ giữ lại 3 file mới nhất
                var files = new DirectoryInfo(backupDir)
                    .GetFiles("*.bak")
                    .OrderByDescending(f => f.LastWriteTime)
                    .ToList();

                if (files.Count > 10)
                {
                    foreach (var oldFile in files.Skip(10))
                    {
                        try
                        {
                            oldFile.Delete();
                        }
                        catch
                        {
                            // bỏ qua file đang bị khóa
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Backup error: " + ex.Message);
            }
        }

        public void BackupDatabaseWithUI()
        {
            //using (BackupProgressForm progressForm = new BackupProgressForm())
            //{
            //    var task = System.Threading.Tasks.Task.Run(() =>
            //    {
            //        BackupDatabase(); // gọi hàm backup gốc
            //    });

            //    // Khi task chạy xong thì đóng form
            //    task.ContinueWith(t =>
            //    {
            //        if (progressForm.InvokeRequired)
            //        {
            //            progressForm.Invoke(new Action(() => progressForm.Close()));
            //        }
            //        else
            //        {
            //            progressForm.Close();
            //        }
            //    });

            //    // Chỉ dùng ShowDialog để form chặn cho đến khi đóng
            //    progressForm.ShowDialog();
            //}
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    BackupDatabase();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Backup error: " + ex.Message);
                }
            });
        }

    }
}
