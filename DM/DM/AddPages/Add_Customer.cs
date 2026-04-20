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
    public partial class Add_Customer : DevExpress.XtraEditors.XtraForm
    {
        //DataBase and Tables
        DBDMMEntities1 db;
        TB_Customers tbAdd;
        public DM.Pages.Page_Customer page;

        //other var
        public int id;
        public Add_Customer()
        {
            InitializeComponent();
        }
        //Add function
        private void Add()
        {
            
                //check
                if (edt_name.Text == "")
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
                    page.LoadData();
                }
            }
         
        
        //Add Data
        private void AddData ()
        {
            try
            {
                db = new DBDMMEntities1();
                tbAdd = new TB_Customers
                {
                    FullName = edt_name.Text,
                    Address = edt_address.Text,
                    Phone = edt_phone.Text,
                    DateT = DateTime.Now
                    ,Debit=0

                };
                db.Entry(tbAdd).State = System.Data.Entity.EntityState.Added;
                db.SaveChanges();
                toastNotificationsManager1.ShowNotification("984bb7ba-9d82-4fed-b2d4-aba13522dcec");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
            }
        }
        //Edit Date
        private void EditData()
        {
            try
            {
                db = new DBDMMEntities1();
                tbAdd = new TB_Customers
                {
                    ID=id,
                    FullName = edt_name.Text,
                    Address = edt_address.Text,
                    Phone = edt_phone.Text,
                    DateT = DateTime.Now,
               

                };
                db.Set<TB_Customers>().AddOrUpdate(tbAdd);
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
            Add();
            Close();
        }
        //Clear Value
        private void ClearData()
        {
            edt_address.Text = edt_name.Text = edt_phone.Text = "";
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
    }
}