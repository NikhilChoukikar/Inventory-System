using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations;
using Spacewood_Project.Models;

namespace Spacewood_Project.Models.ViewModel
{
    public class QuotationViewModel
    {
        //public List<Issue> Issues { get; set; }

        //public int TotalAmount =>(int)Issues.Sum(i => i.Quantity * i.Rate);
        [Key]
        public int Id { get; set; }
        public List<Quotation> Quotations { get; set; }

        // You can add additional properties for summary information or view-specific data
        public decimal GrandTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }

    }
}