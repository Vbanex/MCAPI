
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.DTOs
{
    public class ProductDTO/*(string Name, int Quantity, decimal Price);*/
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

}
