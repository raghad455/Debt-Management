using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using DevExpress.XtraSplashScreen;

namespace DM
{
    public partial class FRM_Strart : SplashScreen
    {
        DBDMMEntities1 db;
        int state;
        

        public FRM_Strart()
        {
            InitializeComponent();
            this.labelCopyright.Text = "Copyright © 2020-" + DateTime.Now.Year.ToString();
        }

        #region Overrides

        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        #endregion

        public enum SplashScreenCommand
        {
        }
        private int CheckStartApp()
        {
            try
            {
                db = new DBDMMEntities1();
                var username = db.TB_Users.Select(x => x.ID).FirstOrDefault();
                if (username > 1)
                {
                   
                    state = 1;
                }
                else
                {
                   
                    state = 2;
                }
            }
            catch { state = 0; }
            return state;
        }

        private async void FRM_Strart_Load(object sender, EventArgs e)
        {

             await Task.Run(() => Thread.Sleep(2000));
            labelStatus.Text = " الاتصال بقاعدة البيانات ";
            var st=   await Task.Run(() => CheckStartApp());
            if (st == 0)
            {

                MessageBox.Show(" هناك خطأ في الاتصال في السيرفر");
                Application.Exit();
            }
            else if(st==1){
              //show login
                AddPages.FRM_UserLogin fRM_User = new AddPages.FRM_UserLogin();
                fRM_User.Show();
                this.Hide();
            }
            else
            {
                Pages.Page_Users userpage = new Pages.Page_Users();
                DM.AddPages.Add_Users add = new AddPages.Add_Users();
                add.id = 0;
                add.page = userpage;
                add.btn_add.Visible = false;
                add.btn_addclose.Text = "اعادة التشغيل +اضافة";


                add.Show();
            }
        }

        private void labelStatus_Click(object sender, EventArgs e)
        {

        }
    }
}