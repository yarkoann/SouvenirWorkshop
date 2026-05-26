using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SouvenirWorkshop.Models
{
    public abstract class Order
    {
        public int OrderNumber { get; set; }
        public Client Client { get; set; }
        public string Status { get; set; }
        public DateTime Deadline { get; set; }


        protected Order()
        {
            Status = "Новый";
            Client = new Client();
        }

        protected Order(int orderNumber, Client client, DateTime deadline)
        {
            OrderNumber = orderNumber;
            Client = client;
            Status = "Новый";
            Deadline = deadline;
        }

        // ПОЛИМОРФИЗМ
        public virtual decimal CalculateCost()
        {
            return 0;
        }

    }
}
