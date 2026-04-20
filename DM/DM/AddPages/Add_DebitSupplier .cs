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
    public partial class Add_DebitSupplier : DevExpress.XtraEditors.XtraForm
    {
        //DataBase and Tables
        DBDMMEntities1 db;
        Debit_Suppliers tbAdd;
        public DM.AddPages.Log_Supplier page;

        //other var
        public int id;
        public int SupplierID;
        public String SupplierName;
        public Add_DebitSupplier()
        {
            InitializeComponent();
        }
        //Add function
        private void Add()
        {
            
                //check
                if (edt_name.Text == ""|| edt_debit.Text=="")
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
                    page.LoadDebitdata();
                }
            }
         
        
        //Add Data
        private void AddData ()
        {
            try
            {
                db = new DBDMMEntities1();
                tbAdd = new Debit_Suppliers
                { FullName = edt_name.Text,
                    Debit = Convert.ToDouble(edt_debit.Text),
                    SupplierName = SupplierName,
                    ID_Supplier=SupplierID,
                    DateT = DateTime.Now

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
                tbAdd = new Debit_Suppliers
                {
                    ID=id,
                    FullName = edt_name.Text,
                    Debit = Convert.ToDouble(edt_debit.Text),
                    SupplierName = SupplierName,
                    ID_Supplier = SupplierID,
                    DateT = DateTime.Now
                };
                db.Set<Debit_Suppliers>().AddOrUpdate(tbAdd);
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
            edt_name.Text = edt_name.Text = edt_debit.Text = "";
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