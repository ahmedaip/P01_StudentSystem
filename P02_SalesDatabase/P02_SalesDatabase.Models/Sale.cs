using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    [Table("Sales")]
    public class Sale
    {

        public int SaleId { get; set; }
        public DateTime Date {  get; set; }

        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; }

        public int StoreID { get; set; }
        [ForeignKey(nameof(StoreID))]
        public Store Store { get; set; }

    }
}
