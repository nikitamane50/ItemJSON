using ItemJson.DataAccess;
using ItemJson.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ItemJson.Repositories
{
    public class ItemRepository
    {
        private readonly DbHelper _db;

        public ItemRepository(IConfiguration config)
        {
            _db = new DbHelper(config);
        }

        public List<Item> GetAllItems()
        {
            List<Item> items = new();

            using var conn = _db.GetConnection();
            conn.Open();
            SqlCommand cmd = new SqlCommand("GetAllItems", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter adapter = new(cmd);
            DataTable dt = new();
            adapter.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                items.Add(new Item
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Name = row["Name"].ToString(),
                    Price = Convert.ToInt32(row["Price"])
                });
            }
            return items;
        }

        public void InsertItems(List<Item> items)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            foreach (var item in items)
            {
                using (SqlCommand cmd = new SqlCommand("InsertOrUpdateItemsFromJsonFile", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FilePath", @"E:\SAPL Assignments\ItemJson.json");
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
