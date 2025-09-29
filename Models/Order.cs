using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EshopApi.Models;

public partial class Order
{
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Date is required")]
    public DateTime? Date { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Total must be a positive number")]
    public double? Total { get; set; }

    [StringLength(150, ErrorMessage = "Status cannot be longer than 150 characters")]
    public string? Status { get; set; }

    [Required(ErrorMessage = "CustomerId is required")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "SalesPersonsId is required")]
    public int SalesPersonsId { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual SalesPerson SalesPersons { get; set; } = null!;
}



























