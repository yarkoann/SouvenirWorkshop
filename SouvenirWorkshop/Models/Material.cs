using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace SouvenirWorkshop.Models
{
    public class Material
    {
        public string Name { get; set; }
        public decimal PricePerUnit { get; set; }

        public Material()
        {
            Name = "";
            PricePerUnit = 0;
        }

        public Material(string name, decimal pricePerUnit)
        {
            Name = name;
            PricePerUnit = pricePerUnit;
        }

        //ИНКАПСУЛ
        public decimal GetTotalPrice(int quantity)
        {
            return PricePerUnit * quantity;
        }
    }
}
