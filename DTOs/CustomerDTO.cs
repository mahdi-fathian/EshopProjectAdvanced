using System.ComponentModel.DataAnnotations;

namespace EshopApi.DTOs
{
    public class CustomerDTO
    {
        public int CustomerId { get; set; }

        [Required]
        [StringLength(150)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Address { get; set; }

        [StringLength(150)]
        public string? City { get; set; }

        [StringLength(150)]
        public string? State { get; set; }

        [StringLength(150)]
        public string? ZipCode { get; set; }

       
        public List<OrderSummaryDTO>? Orders { get; set; }
    }

    public class OrderSummaryDTO  
    {
        public int OrderId { get; set; }
        public DateTime? Date { get; set; }
        public double? Total { get; set; }
        public string? Status { get; set; }
    }
}





