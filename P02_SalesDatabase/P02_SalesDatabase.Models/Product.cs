using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    [Table("Products")]
    public class Product
    {
        public int ProductId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        ICollection<Sale> Sales { get; set; }

        public string Description { get; set; }
    }
}
