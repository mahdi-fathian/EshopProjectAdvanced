using System.ComponentModel.DataAnnotations;

namespace EshopApi.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "FirstName is required")]
    [StringLength(150, ErrorMessage = "FirstName cannot be longer than 150 characters")]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = "LastName is required")]
    [StringLength(150, ErrorMessage = "LastName cannot be longer than 150 characters")]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [StringLength(150, ErrorMessage = "Email cannot be longer than 150 characters")]
    public string? Email { get; set; }

    [StringLength(150, ErrorMessage = "Address cannot be longer than 150 characters")]
    public string? Address { get; set; }

    [StringLength(150, ErrorMessage = "City cannot be longer than 150 characters")]
    public string? City { get; set; }

    [StringLength(150, ErrorMessage = "State cannot be longer than 150 characters")]
    public string? State { get; set; }

    [StringLength(150, ErrorMessage = "ZipCode cannot be longer than 150 characters")]
    public string? ZipCode { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}







