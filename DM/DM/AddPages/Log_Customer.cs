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
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Threading;

namespace DM.AddPages
{
    public partial class Log_Customer : DevExpress.XtraEditors.XtraForm
    {
        DBDMMEntities1 db;
        Debite_Customer tbAdd;
        PyamnetCustomer tbpayment;
        int id;
        int SuppierID;
        String Paymnetvalue;
        double Payment;
        double Debit;
        double PaymentRs;
        public Log_Customer()
        {
            InitializeComponent();

        }
        //load Debit Data
        public void LoadDebitdata()
        {
            try
            {
                id = Convert.ToInt32(txt_id.Text);
                db = new DBDMMEntities1();

                gridControl1.DataSource = db.Debite_Customer.Where(x => x.ID_Supplier == id).ToList();
            }
            catch
            {
            }

        }
        private void LoadPaymentsdata()
        {
            try
            {
                id = Convert.ToInt32(txt_id.Text);
                db = new DBDMMEntities1();

                gridControl2.DataSource = db.PyamnetCustomer.Where(x => x.ID_Supplier == id).ToList();
            }
            catch
            {
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Log_Supplier_Load(object sender, EventArgs e)
        {
            LoadDebitdata();
            LoadPaymentsdata();
        }
        // Add Debit Data Event
        private void btn_addedit_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(txt_id.Text);
            var SupplierName = txt_name.Text;
            DM.AddPages.Add_DebitCustomer add = new AddPages.Add_DebitCustomer();
            add.id = 0;
            add.btn_add.Text = "أضافة ";
            add.btn_addclose.Text = "أضافة +غلق ";
            add.page = this;
            add.SupplierID = id;
            add.SupplierName = SupplierName;
            add.Show();

        }
        // Edit Debit Data Event
        private void btn_edtdebit_Click(object sender, EventArgs e)
        {
            try
            {
                id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                if (id > 0)
                {
                    db = new DBDMMEntities1();
                    var supplierid = Convert.ToInt32(txt_id.Text);
                    var SupplierName = txt_name.Text;
                    DM.AddPages.Add_DebitCustomer add = new AddPages.Add_DebitCustomer();
                    add.id = id;
                    add.btn_add.Text = "تعديل ";
                    add.btn_addclose.Text = "تعديل +غلق ";
                    add.page = this;
                    add.SupplierID = supplierid;
                    add.SupplierName = SupplierName;
                    add.edt_name.Text = Convert.ToString(gridView1.GetFocusedRowCellValue("FullName"));
                    add.edt_debit.Text = Convert.ToString(gridView1.GetFocusedRowCellValue("Debit"));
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
        // Delete Debit Data Event 
        private void btn_delete_Click(object sender, EventArgs e)
        {
            var rs = MessageBox.Show("هل انت متاكد من هذا الاجراء , لايمكن استرجاع البيانات ", "اجراء حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                try
                {
                    id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("ID"));
                    if (id > 0)
                    {
                        db = new DBDMMEntities1();
                        tbAdd = db.Debite_Customer.Where(x => x.ID == id).FirstOrDefault();
                        db.Entry(tbAdd).State = EntityState.Deleted;
                        db.SaveChanges();
                        LoadDebitdata();
                        DebitPaymentCal();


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
        //Debit Data Print Event
        private void btn_print_Click(object sender, EventArgs e)
        {
            gridControl1.ShowPrintPreview();
        }
        // Add Payment Data Event 
        private void btn_paymentadd_Click(object sender, EventArgs e)
        {
            Paymnetvalue = XtraInputBox.Show("ااكتب المبلغ المراد دفعه ", "عمل الدفعه ", "0");
            if (Paymnetvalue != "0" && Paymnetvalue != null)
            {
                //make Payment
                AddPayment();
                LoadPaymentsdata();
                MessageBox.Show("تم عمل الدفعة بنجاح ");
            }
            else
            {
                MessageBox.Show("اكتب المبلغ  المراد دفعة  اولا ");
            }
        }
        //Add Payment Function 
        private void AddPayment()
        {
            try
            {
                db = new DBDMMEntities1();
                SuppierID = Convert.ToInt32(txt_id.Text);
                var SupplierName = txt_id.Text;
                var tbpayment = new PyamnetCustomer
                {

                    Payment = Convert.ToDouble(Paymnetvalue),
                    SupplierName = SupplierName,
                    ID_Supplier = SuppierID,
                    DateT = DateTime.Now

                };
                db.Entry(tbpayment).State = System.Data.Entity.EntityState.Added;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
            }
        }
        //Edite Payment Event

        private void btn_paymentedit_Click(object sender, EventArgs e)
        {
            String CurrValue = Convert.ToString(gridView1.GetFocusedRowCellValue("Payment"));
            Paymnetvalue = XtraInputBox.Show("ااكتب المبلغ المراد دفعه ", "عمل الدفعه ",CurrValue);
            if (Paymnetvalue != "0" && Paymnetvalue != null)
            {
                //Edit Payment
                EditPayment();
                LoadPaymentsdata();
                MessageBox.Show("تم عمل الدفعة بنجاح ");
            }
            else
            {
                MessageBox.Show("اكتب المبلغ  المراد دفعة  اولا ");
            }
        }
        //Add Payment Fnction 
        private void EditPayment()
        {
            try
            {
             id = Convert.ToInt32(gridView2.GetFocusedRowCellValue("ID"));
                if (id > 0)
                {
  db = new DBDMMEntities1();
                SuppierID = Convert.ToInt32(txt_id.Text);
                
                var SupplierName = txt_id.Text;
                var tbpayment = new PyamnetCustomer
                {
                    ID = id,
                    Payment = Convert.ToDouble(Paymnetvalue),
                    SupplierName = SupplierName,
                    ID_Supplier = SuppierID,
                    DateT = DateTime.Now

                };
                db.Set<PyamnetCustomer>().AddOrUpdate(tbpayment);
                db.SaveChanges();
                }
                else
                {
                    MessageBox.Show("لا توجد بيانات لتعديلها ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
            }

        }
        // Delete Payment Event
        private void vtn_paymentdelete_Click(object sender, EventArgs e)
        {
            var rs = MessageBox.Show("هل انت متاكد من هذا الاجراء , لايمكن استرجاع البيانات ", "اجراء حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                try
                {
                    id = Convert.ToInt32(gridView2.GetFocusedRowCellValue("ID"));
                    if (id > 0)
                    {
                        db = new DBDMMEntities1();
                        tbpayment = db.PyamnetCustomer.Where(x => x.ID == id).FirstOrDefault();
                        db.Entry(tbpayment).State = EntityState.Deleted;
                        db.SaveChanges();
                        LoadPaymentsdata();
                        DebitPaymentCal();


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
        // Print Payment Event 
        private void btn_paymentprint_Click(object sender, EventArgs e)
        {
            gridControl2.ShowPrintPreview();

        }
        //cal debit and payment
        private void DebitPaymentCal()
        {
            try
            {
               id = Convert.ToInt32(txt_id.Text);
                db = new DBDMMEntities1();
                //Get Debit
                Debit = (double )db.Debite_Customer.Where(x => x.ID_Supplier == id).Select(x => x.Debit).ToArray().Sum();
                Payment = (double)db.PyamnetCustomer.Where(x => x.ID_Supplier == id).Select(x => x.Payment).ToArray().Sum();
                PaymentRs = Debit - Payment;
                //set data
                txt_debit.Text = "الديـــون:" + Debit.ToString();
                txt_payment.Text = "المدفوع:" + Payment.ToString();
                txt_paymentrs.Text = "المتبقي:" + PaymentRs.ToString();

            }
            catch
            {

            }
        }

        private void Log_Supplier_Activated(object sender, EventArgs e)
        {
            DebitPaymentCal();
        }

        private void txt_name_Click(object sender, EventArgs e)
        {

        }

        private async void btn_logclear_Click(object sender, EventArgs e)
        {
            var rs = MessageBox.Show("هل انت متاكد من هذا الاجراء , لايمكن استرجاع البيانات ", "اجراء حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {//Loading .......
                this.Text = "الرجاء الانتظار بينما يتم تنظيف السجل ";
                Thread.Sleep(2000);
                //Clear Debit 
                this.Text = "   تنظيف سجل الديون";
                await Task.Run(() => LogDebitClearData());
                this.Text = "  تنظيف الدفعات";
                //Clear Payment 
                await Task.Run(() => LogPaymentClearData());
                MessageBox.Show("تم  تنظيف السجل بنجاح ");
                this.Text = "  سجل العملاء";
                LoadPaymentsdata();
                LoadDebitdata();
            }
        }
        //Clear Debit Data
        private void LogDebitClearData()
        {
            
            try
            {
                id = Convert.ToInt16(txt_id.Text);
                db = new DBDMMEntities1();
                var Debit_List = db.Debite_Customer.Select(x => x.ID).ToArray();
                for (int i = 0;  i < Debit_List.Length; i++)
                {
                    tbAdd = db.Debite_Customer.Where(x => x.ID_Supplier == id).FirstOrDefault();
                    db.Entry(tbAdd).State = EntityState.Deleted;
                    db.SaveChanges();
                }

            }
            catch
            {

            }
        }
        //Clear Payment Data
        private void LogPaymentClearData()
        {

            try
            {
                id = Convert.ToInt16(txt_id.Text);
                db = new DBDMMEntities1();
                var Debit_List = db.PyamnetCustomer.Select(x => x.ID).ToArray();
                for (int i = 0; i < Debit_List.Length; i++)
                {
                    tbpayment = db.PyamnetCustomer.Where(x => x.ID_Supplier == id).FirstOrDefault();
                    db.Entry(tbpayment).State = EntityState.Deleted;
                    db.SaveChanges();
                }

            }
            catch
            {

            }
        }
    } }