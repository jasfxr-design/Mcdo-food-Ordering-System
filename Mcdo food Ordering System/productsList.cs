using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Mcdo_food_Ordering_System
{
    internal class productsList
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jasfer\OneDrive\Documents\Foodorderingsystem.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";

        public int ID { set; get; }
        public string ProductId { set; get; }
        public string ProductName { set; get; }
        public string Category {  set; get; }
        public string Stock {  set; get; }
        public string Price { set; get; }
        public string Status { set; get; }
        public string Image {  set; get; }
        public string DateInsert { set; get; }
        public string DateUpdate { set; get; }

        public List<productsList> productsListData()
        {
            List<productsList> listData = new List<productsList>();

            using (SqlConnection connect = new SqlConnection(connection))
            {
                connect.Open();

                string selectData = "SELECT * FROM products";

                using (SqlCommand cmd = new SqlCommand(selectData, connect))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

               

                    while (reader.Read())
                    {
                        productsList pList = new productsList();

                        pList.ID = (int)reader["id"];
                        pList.ProductId = reader["productid"].ToString();
                        pList.ProductName = reader["productname"].ToString();
                        pList.Category = reader["category"].ToString();
                        pList.Stock = reader["stock"].ToString();
                        pList.Price = reader["price"].ToString();
                        pList.Status = reader["status"].ToString();
                        pList.Image = reader["image"].ToString();
                        pList.DateInsert = reader["date_insert"] == DBNull.Value ? "" : Convert.ToDateTime(reader["date_insert"]).ToString("MM-dd-yyyy");
                        pList.DateUpdate = reader["date_update"] == DBNull.Value ? "" : Convert.ToDateTime(reader["date_update"]).ToString("MM-dd-yyyy");




                        listData.Add(pList);

                    }

                }
            }

            return listData;
        }
        
            
        


    }
}
