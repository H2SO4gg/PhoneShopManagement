using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneShopPro
{
    
        public class CartItem
        {
            public string ProductId { get; set; }
            public string Name { get; set; }
            public string Model { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public DateTime Date { get; set; }

        public decimal Total => Price * Quantity;
         

        public string Id   
        {
            get { return this.ProductId; }
            set { this.ProductId = value; }
        }
    }

   
}
