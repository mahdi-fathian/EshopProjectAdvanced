using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EshopApi.Models;

public partial class Product
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "ProductName is required")]
    [StringLength(150, ErrorMessage = "ProductName cannot be longer than 150 characters")]
    public string? ProductName { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Size must be a positive number")]
    public int? Size { get; set; }

    [StringLength(150, ErrorMessage = "Varienty cannot be longer than 150 characters")]
    public string? Varienty { get; set; }

    [Required(ErrorMessage = "Price is required")]
    [Range(0, int.MaxValue, ErrorMessage = "Price must be a positive number")]
    public int? Price { get; set; }

    [StringLength(150, ErrorMessage = "Status cannot be longer than 150 characters")]
    public string? Status { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}







