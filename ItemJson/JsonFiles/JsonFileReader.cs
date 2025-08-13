using ItemJson.Models;
using System.Text.Json;

namespace ItemJson.Services
{
    public class JsonService
    {
        public List<Item> ReadItemsFromJsonFile(string jsonFilePath)
        {
            var jsonString = File.ReadAllText(jsonFilePath);
            var items = JsonSerializer.Deserialize<List<Item>>(jsonString);

            return items ?? new List<Item>();
        }
    }
}
