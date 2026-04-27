using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    [Table("Stores")]
    public class Store
    {
        public int StoreId { get; set; }
        [MaxLength(80)]
        public string Name { get; set; }
        ICollection<Sale> Sales { get; set; }
    }
}
