using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace _1stApp
{
    public static class CustomerManager
    {
        public static List<Customers> GetAll(LoanTrainingDB db)
        {
            return db.Customers
                 .OrderBy(customer => customer.Id)
                 .ToList();

        }
        //getall
        //GetById

        public static Customers GetById(LoanTrainingDB db, int Id)
        {
            return db.Customers
                 .Where(customer => customer.Id == Id).FirstOrDefault();

        }
        //Add and Update 

        // proper comemnt //todo 

        public static Customers Update(LoanTrainingDB db, Customers customer)
        {
            //update 
            if (customer.Id > 0)
            {
                var cust = db.Customers.Where(x => x.Id == customer.Id).FirstOrDefault();// check whether customer exist with this Id 

                if (cust == null) // checkl for null 
                {
                    cust.CustomerName = customer.CustomerName;
                    cust.City = customer.City;
                }


            }
            else //add 
            {
                db.Customers.Add(customer);
                db.SaveChanges();

            }

            return customer; //TOTO retunr the Id 

        }
        //Delete 
        //TODO Return tru and false based on action persmoed result 
        public static void Delete(LoanTrainingDB db, int Id)
        {

            if (Id > 0)
            {
                var cust = db.Customers.Where(x => x.Id == Id).FirstOrDefault();// check whether customer exist with this Id 

                if (cust == null) // checkl for null 
                {
                    db.Remove(cust);
                    db.SaveChanges();
                }
            }

        }


        // TODO Private Funsiton get by id 

    }
}
