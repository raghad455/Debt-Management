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
    public partial class Add_Users : DevExpress.XtraEditors.XtraForm
    {
        //DataBase and Tables
        DBDMMEntities1 db;
        TB_Users tbAdd;
        public DM.Pages.Page_Users page;

        //other var
        public int id;
        public Add_Users()
        {
            InitializeComponent();
        }
        //Add function
        private void Add()
        {
            
                //check
                if (edt_name.Text == ""|| edt_password.Text == "" || edt_username.Text == "" ||edt_role.SelectedItem==null)
                {
                    MessageBox.Show(" بعض الحقول مطلوبة ", "بعض الحقول مطلوبة ", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else
                {
                    //check if Add or Edit
                    if (id == 0)
                    {
                        //Add
                        AddData();
                        ClearData();
                    }
                    else
                    {
                        //Edit
                        EditData();
                    }
                    //page.LoadData();
                }
            }
         
        
        //Add Data
        private void AddData ()
        {
            try
            {
                db = new DBDMMEntities1();
                tbAdd = new TB_Users
                {
                    FullName = edt_name.Text,
                    UserName=edt_username.Text,
                    Password=edt_password.Text,
                    Role=edt_role.SelectedItem.ToString(),
                    DateT=DateTime.Now

                };
                db.Entry(tbAdd).State = System.Data.Entity.EntityState.Added;
                db.SaveChanges();
                toastNotificationsManager1.ShowNotification("984bb7ba-9d82-4fed-b2d4-aba13522dcec");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //Edit Date
        private void EditData()
        {
            try
            {
                db = new DBDMMEntities1();
                tbAdd = new TB_Users
                {
                    ID=id,
                    FullName = edt_name.Text,
                    UserName = edt_username.Text,
                    Password = edt_password.Text,
                    Role = edt_role.SelectedItem.ToString(),
                    DateT = DateTime.Now


                };
                db.Set<TB_Users>().AddOrUpdate(tbAdd);
                db.SaveChanges();
                toastNotificationsManager1.ShowNotification("ab99d115-72c8-4eb2-866f-6509c2691d34");
            }
            catch (Exception ex)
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
            if (btn_addclose.Text== "اعادة التشغيل +اضافة")
            {
                Add();
                Application.Restart();
            }
            else { 
            Add();
            Close();
            }
        }
        //Clear Value
        private void ClearData()
        {
            edt_password.Text = edt_name.Text = edt_username.Text = "";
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

        private void Add_Users_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (btn_addclose.Text == "اعادة التشغيل +اضافة")
            {
               
                Application.Exit();
            }
        }
    }
}