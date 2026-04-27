using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    [Table("Customers")]
    public class Customer
    {
        public int CustomerId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(80)]
        [Unicode(false)]
        public string Email { get; set; }
        public string CreaditCardNumber { get; set; }
        ICollection<Sale> Sales { get; set; }
    }
}
