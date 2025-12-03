using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_Oral_Data_StuctureProject
{
    internal class Order
    {
        /*
        //public int OrderId { get; set; }
        //public List<Product> Items { get; set; } = new List<Product>();
        //public double TotalPrice { get; set; }*/
        public int OrderId;
        public ArrayList Items = new ArrayList();
        public double TotalPrice;
    }
}
