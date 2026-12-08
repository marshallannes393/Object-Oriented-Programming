using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GroceryStore
{
    public class InventoryRepository
    {
        private readonly string _connectionstring = @"Server=DragonSlayer\SQLEXPRESS;Database=GroceryStoreDB;Integrated Security=True;TrustServerCertificate=True;";

        public void SaveItem(Item item)
        {
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = "INSERT INTO Items (Category, Name, Price) VALUES (@Category, @Name, @Price)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Category", item.GetCategory());
                cmd.Parameters.AddWithValue("@Name", item.GetName());
                cmd.Parameters.AddWithValue("@Price", item.GetPrice());

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Item> GetAllItems()
        {
            List<Item> items = new List<Item>();
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                string query = "SELECT Id, Category, Name, Price FROM Items";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Item newItem = new Item();
                    newItem.SetId(Convert.ToInt32(reader["Id"]));
                    newItem.SetCategory(reader["Category"].ToString());
                    newItem.SetName(reader["Name"].ToString());
                    newItem.SetPrice(Convert.ToInt32(reader["Price"]));
                    items.Add(newItem);
                }
            }
            return items;
        }

        public void RewriteAllItems(List<Item> itemsToKeep)
        {
            using (SqlConnection conn = new SqlConnection(_connectionstring))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Items", conn);
                cmd.ExecuteNonQuery();

                for (int i = 0; i < itemsToKeep.Count; i++)
                {
                    string query = "INSERT INTO Items (Category, Name, Price) VALUES (@Category, @Name, @Price)";
                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Category", itemsToKeep[i].GetCategory());
                    cmd.Parameters.AddWithValue("@Name", itemsToKeep[i].GetName());
                    cmd.Parameters.AddWithValue("@Price", itemsToKeep[i].GetPrice());
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}