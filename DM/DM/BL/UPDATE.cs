using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DM.BL
{
    public class UPDATE
    {
        // Database and table
        DBDMMEntities1 db;
        TB_Supplier TBSuppliers;
        PaymentSuppliers tbPayment;
        Debit_Suppliers tbdebit;
        int id;
        double Payment;
        double Debit;
        double PaymentRs;
        public void SupplierDataUpdate()
        {
            try
            {
                db = new DBDMMEntities1();
                var SupplierIDList = db.TB_Supplier.Select(x => x.ID).ToArray();
                for (int i = 0; i < SupplierIDList.Length; i++)
                {
                    id = SupplierIDList[i];



                    //Get Debit
                    Debit = (double)db.Debit_Suppliers.Where(x => x.ID_Supplier == id).Select(x => x.Debit).ToArray().Sum();
                    Payment = (double)db.PaymentSuppliers.Where(x => x.ID_Supplier == id).Select(x => x.Payment).ToArray().Sum();
                    PaymentRs = Debit - Payment;
                    TBSuppliers = db.TB_Supplier.Where(x => x.ID == id).FirstOrDefault();
                    TBSuppliers.Debit = PaymentRs;
                    db.Entry(TBSuppliers).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();

                } 

            }
            catch
            {

            }
        }
        public void CustomerDataUpdate()
        {
            try
            {
                db = new DBDMMEntities1();
                var SupplierIDList = db.TB_Customers.Select(x => x.ID).ToArray();
                for (int i = 0; i < SupplierIDList.Length; i++)
                {
                    id = SupplierIDList[i];



                    //Get Debit
                    Debit = (double)db.Debite_Customer.Where(x => x.ID_Supplier == id).Select(x => x.Debit).ToArray().Sum();
                    Payment = (double)db.PyamnetCustomer.Where(x => x.ID_Supplier == id).Select(x => x.Payment).ToArray().Sum();
                    PaymentRs = Debit - Payment;
                   var TBcustomer = db.TB_Customers.Where(x => x.ID == id).FirstOrDefault();
                   TBcustomer.Debit = PaymentRs;
                    db.Entry(TBcustomer).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();

                }

            }
            catch
            {

            }
        }

    }
}
