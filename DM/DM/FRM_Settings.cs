using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.IO;

namespace DM
{
    public partial class FRM_Settings : DevExpress.XtraEditors.XtraForm
    {
        MemoryStream ma;
        private DBDMMEntities1 db ;
        public FRM_Settings()
        {
            InitializeComponent();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            SaveSettings();
        }
         private void SetSettings()
        {
            var compname = Properties.Settings.Default.CompanyName;
            var compdes = Properties.Settings.Default.CompanyDec;
            txt_name.Text = compname;
            txt_desc.Text = compdes;
            try{
                var imgebyt = Convert.FromBase64String( Properties.Settings.Default.Logo);
                ma = new MemoryStream(imgebyt);
                pic_logo.Image = Image.FromStream(ma);
            }
            catch { }
        }
        private void SaveSettings()
        {
            Properties.Settings.Default.CompanyName = txt_name.Text;
            Properties.Settings.Default.CompanyDec = txt_desc.Text;
            try
            {
                ma = new MemoryStream();
                pic_logo.Image.Save(ma,System.Drawing.Imaging.ImageFormat.Png);
                Properties.Settings.Default.Logo = Convert.ToBase64String(ma.ToArray());
            }
            catch { }
            Properties.Settings.Default.Save();
            MessageBox.Show(" تم حفظ الاعدادات بنجاح");
        }

        private void FRM_Settings_Load(object sender, EventArgs e)
        {
            SetSettings();
        }

        private async void btn_backup_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog folder = new FolderBrowserDialog();

                var rs = folder.ShowDialog();
                if (rs == DialogResult.OK)
                {
                    pn_Progress.Visible = true;
                    var result = await Task.Run(() => BackUp(folder));
                    if (result == true)
                    {
                        MessageBox.Show("تم النسخ الاحتياطي بنجاح ");
                        pn_Progress.Visible = false;
                    }
                    else
                    {
                        MessageBox.Show(" c خطأ, لا يمكن النسخ الاحتياطي الى المسار المحدددو الرجاء تحديد مسار مختلف , تذكر لاتحدد القرص ");
                        pn_Progress.Visible = false;
                    }
                }
            }
            catch {
                MessageBox.Show(" c خطأ, لا يمكن النسخ الاحتياطي الى المسار المحدددو الرجاء تحديد مسار مختلف , تذكر لاتحدد القرص ");
                pn_Progress.Visible = false;
            }
            
        }
        private bool BackUp(FolderBrowserDialog folder)
        {
            try
            {
                db = new DBDMMEntities1();
                String dbname = db.Database.Connection.Database;
                String dbBackUp = "DMMback" + DateTime.Now.ToString("yyyyMMDDHHmm");
                var fullpath = folder.SelectedPath.ToString() + dbBackUp + ".bak";
                String sqlCommand = @"BACKUP DATABASE[{0}] TO DISK = '" + fullpath + "'WITH NOFORMAT,NOINIT,NAME = N'DBMDD',SKIP,NOREWIND,NOUNLOAD,STATS=10";
                int path = db.Database.ExecuteSqlCommand(System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction, String.Format(sqlCommand, dbname, dbBackUp));
                return true;

            }
            catch {
                return false;
            }
        }

        private  async void btn_restore_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog folder = new OpenFileDialog();
                var rs = folder.ShowDialog();
                if (rs == DialogResult.OK)
                {
                    pn_Progress.Visible = true;
                    var result = await Task.Run(() => Restore(folder));
                    if (result == true)
                    {
                        pn_Progress.Visible = false;
                        MessageBox.Show(" تم اعادة النسخة الاحتياطية بنجاح ");
                    }
                    else
                    {
                        pn_Progress.Visible = false;
                        MessageBox.Show(" لم يتم عمل اعادة للنسخة الاحتياطية , قم بتجربة تشغيل البرنامج كمسؤول حتى تتمكن من اتمام العملية ");

                    }
                }
            }
            catch(Exception ex )
            {
                pn_Progress.Visible = false;
                MessageBox.Show(" لم يتم عمل اعادة للنسخة الاحتياطية !!! , قم بتجربة تشغيل البرنامج كمسؤول حتى تتمكن من اتمام العملية ",ex.Message);

            }

        }
        private bool Restore(OpenFileDialog folder)
        {
            try
            {
                db = new DBDMMEntities1();
                String dbname = db.Database.Connection.Database;
                String sqlCommand = @"Use master;Restore DATABASE [{0}]from DISK ='" + folder.FileName + "'";
                int path = db.Database.ExecuteSqlCommand(System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction, string.Format(sqlCommand, dbname));
                return true;

            }
            catch {
                return false;

            }
        }


    }
}