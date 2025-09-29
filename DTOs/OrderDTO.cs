using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EshopApi.DTOs
{
    public class OrderDTO
    {
        public int OrderId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Range(0, double.MaxValue)]
        public double Total { get; set; }

        [StringLength(150)]
        public string? Status { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int SalesPersonsId { get; set; }

        public CustomerSummaryDTO? Customer { get; set; }  

        public SalesPersonSummaryDTO? SalesPerson { get; set; } 

        public List<OrderItemDTO>? OrderItems { get; set; }
    }

    public class CustomerSummaryDTO
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
    }

    public class SalesPersonSummaryDTO
    {
        public int SalesPersonId { get; set; }
        public string FullName { get; set; } = string.Empty;
    }

    public class OrderItemDTO
    {
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public ProductSummaryDTO? Product { get; set; }
    }

    public class ProductSummaryDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int? Price { get; set; }
    }
}





