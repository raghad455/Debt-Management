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
using System.Data.Entity.Migrations;

namespace DM.AddPages
{
    public partial class FRM_UserLogin : DevExpress.XtraEditors.XtraForm
    {
        //DataBase and Tables
        DBDMMEntities1 db;
        TB_Users tbAdd;
        public DM.Pages.Page_Users page;

        //other var
        public int id;
        public FRM_UserLogin()
        {
            InitializeComponent();
        }
        //Add function
        private void Add()
        {
            
                //check
                if (edt_password.Text == "" || edt_username.Text == "" )
                {
                    MessageBox.Show(" بعض الحقول مطلوبة ", "بعض الحقول مطلوبة ", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else
                {
                Login();
                }
            }
         
        
        //Add Data
        private void Login ()
        {
            Main main = new Main();
            try
            {
                db = new DBDMMEntities1();
                tbAdd = db.TB_Users.Where(x => x.UserName == edt_username.Text && x.Password == edt_password.Text).FirstOrDefault();
               if (tbAdd.ID !=null)
                {
               if (tbAdd.Role=="مستخدم ")
                {
                    main.btn_report.Visible = false;
                    main.btn_settings.Visible = false;
                    main.btn_users.Visible = false;
                }
                main.txt_username.Caption = tbAdd.FullName;
                main.txt_role.Caption = tbAdd.Role;

                main.Show();
                Hide();
            }
                else
                {
                    MessageBox.Show("هنالك خطا في معلومات تسجيل الدخول ");

                }
                }
                
            catch(Exception ex)
            {
               MessageBox.Show(ex.Message);
            }
        }
       
        //Add void
        private void btn_add_Click(object sender, EventArgs e)
        {
            Add();
            

        }
        //Add and Close 
        private void btn_addclose_Click(object sender, EventArgs e)
        {
            Add();
            Close();
        }
        //Clear Value
        private void ClearData()
        {
            edt_password.Text= edt_username.Text = "";
        }

        private void edt_address_TextChanged(object sender, EventArgs e)
        {

        }

        private void edt_phone_TextChanged(object sender, EventArgs e)
        {

        }

        private void edt_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FRM_UserLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {






        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}