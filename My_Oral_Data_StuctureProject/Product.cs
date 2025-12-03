using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_Oral_Data_StuctureProject
{
    internal class Product
    {
        public int Id;
        public string Name;
        public double Price;

        public Product(int Id, string Name, double Price)
        {
            this.Id = Id;
            this.Name = Name;
            this.Price = Price;
        }
    }
}

