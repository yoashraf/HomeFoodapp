using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace HomeFoodapp.Data.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int OrderId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; } = null!;
        // VodafoneCash / InstaPay / Fawry / Card

        [Required, MaxLength(50)]
        public string PaymentStatus { get; set; } = null!;
        // Pending / Paid / Failed

        [MaxLength(100)]
        public string? TransactionId { get; set; }

        public DateTime? PaidAt { get; set; }

        public Order Order { get; set; } = null!;
    }
}