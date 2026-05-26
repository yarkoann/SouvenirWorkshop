using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;



namespace SouvenirWorkshop.Models
{

    //НАСЛЕДОВАНИЕ Order
    public class SouvenirOrder : Order
    {

        public Material Material { get; set; }
        public int Quantity { get; set; }
        public decimal WorkPrice { get; set; }

        // пустой конструктор для JSON
        public SouvenirOrder() : base()
        {
            Material = new Material();
        }

        
        public SouvenirOrder(int orderNumber, Client client, DateTime deadline,
                             Material material, int quantity, decimal workPrice)
            : base(orderNumber, client, deadline)
            //наследует от номер_заказа, клиента и срок выполн

        {
            Material = material;
            Quantity = quantity;
            WorkPrice = workPrice;
        }

        // ПОЛИМОРФИЗМ
        public override decimal CalculateCost()
        {
            if (Material == null)
                return WorkPrice;
            decimal materialCost = Material.GetTotalPrice(Quantity);
            return materialCost + WorkPrice;
        }
    }
}