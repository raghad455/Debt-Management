using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.Entity;

namespace DM.Pages
{
    public partial class Page_Suppliers : DevExpress.XtraEditors.XtraUserControl
    {
        //DataBase and Tables
        DBDMMEntities1 db;
        TB_Supplier tbAdd;
        int id;
        public Page_Suppliers()
        {
            InitializeComponent();
            LoadData();
            
        }
        public void LoadData()
        {
            DM.DBDMMEntities1 dbContext = new DM.DBDMMEntities1();
            // Call the LoadAsync method to asynchronously get the data for the given DbSet from the database.
            dbContext.TB_Supplier.LoadAsync().ContinueWith(loadTask =>
            {
                // Bind data to control when loading complete
                gridControl1.DataSource = dbContext.TB_Supplier.Local.ToBindingList();
            }, System.Threading.Tasks.TaskScheduler.FromCurrentSynchronizationContext());

        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            try
            {
                DM.AddPages.Add_Supplier add = new AddPages.Add_Supplier();
                add.id = 0;
                add.btn_add.Text = "اضافة";
                add.btn_addclose.Text = "اضافة+غلق";
                add.page = this;
                add.Show();
            }
            catch
            {

            }


        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            try { 
            id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                if (id > 0)
                {
                    db = new DBDMMEntities1();
                    tbAdd = db.TB_Supplier.Where(x => x.ID == id).FirstOrDefault();
                    DM.AddPages.Add_Supplier add = new AddPages.Add_Supplier();
                    add.id = id;
                    add.btn_add.Text = "تعديل ";
                    add.btn_addclose.Text = "تعديل +غلق ";
                    add.edt_name.Text = tbAdd.FullName;
                    add.edt_address.Text = tbAdd.Address;
                    add.edt_phone.Text = tbAdd.Phone;
                    add.page = this;
                    add.Show();
                }
                else
                {
                    MessageBox.Show("لا توجد بيانات لتعديلها ");
                }
        }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
            }

        private void btn_delete_Click(object sender, EventArgs e)
 { var rs = MessageBox.Show("هل انت متاكد من هذا الاجراء , لايمكن استرجاع البيانات ","اجراء حذف",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
               if (rs == DialogResult.Yes)
            {
              try
            {
                id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                if (id > 0)
                {
                    db = new DBDMMEntities1();
                    tbAdd = db.TB_Supplier.Where(x => x.ID == id).FirstOrDefault();
                        db.Entry(tbAdd).State = EntityState.Deleted;
                        db.SaveChanges();
                        LoadData();
                }
                else
                {
                    MessageBox.Show("لا توجد بيانات لحذفها ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            }
           
        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            gridControl1.ShowPrintPreview();
        }

        private void btn_log_Click(object sender, EventArgs e)
        {
            try
            {
                id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                if (id > 0)
                {
                    db = new DBDMMEntities1();
                    tbAdd = db.TB_Supplier.Where(x => x.ID == id).FirstOrDefault();
                    DM.AddPages.Log_Supplier add = new AddPages.Log_Supplier();
                    add.txt_id.Text = id.ToString();
                    add.txt_name.Text = tbAdd.FullName.ToString();
                    add.Show();


                }
                else
                {
                    MessageBox.Show("لا توجد بيانات لتعديلها ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
