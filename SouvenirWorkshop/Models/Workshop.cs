using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace SouvenirWorkshop.Models
{
    public class Workshop
    {
        public List<SouvenirOrder> Orders { get; set; }
        public List<Material> Materials { get; set; }

        public Workshop()
        {
            Orders = new List<SouvenirOrder>();
            Materials = new List<Material>();
        }


        //добавл
        public void AddOrder(SouvenirOrder order)
        {
            Orders.Add(order);
        }


        //сохран
        public void SaveToFile(string filename)
        {
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                WriteIndented = true
            };
            var json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(filename, json);
        }

        //из_файла
        public static Workshop LoadFromFile(string filename)
        {
            if (!File.Exists(filename))
                return new Workshop();

            var json = File.ReadAllText(filename);
            return JsonSerializer.Deserialize<Workshop>(json) ?? new Workshop();
        }
    }
}
