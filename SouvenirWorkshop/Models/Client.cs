using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace SouvenirWorkshop.Models
{
    public class Client
    {
        public string Name { get; set; }
        public string Phone { get; set; }

        public Client()
        {
            Name = "";
            Phone = "";
        }

        public Client(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        //ИНКАПСУЛ
        public string GetInfo()
        {
            return $"{Name} (тел.: {Phone})";
        }
    }
}