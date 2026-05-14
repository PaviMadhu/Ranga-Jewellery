// RangaJewellery.UI/Program.cs

using System;
using System.Windows.Forms;
using OfficeOpenXml;
using RangaJewellery.DAL;

namespace RangaJewellery.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Test DB connection before launching
            if (!DatabaseHelper.TestConnection())
            {
                var result = MessageBox.Show(
                    "Cannot connect to the database.\n\n" +
                    "Please ensure SQL Server is running and the connection string in App.config is correct.\n\n" +
                    "Default connection: Server=.\\SQLEXPRESS;Database=RangaJewellery\n\n" +
                    "Would you like to continue anyway?",
                    "Database Connection Failed",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No) return;
            }

            Application.Run(new Forms.frmLogin());
        }
    }
}
