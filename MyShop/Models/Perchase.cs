// naif
using System.ComponentModel.DataAnnotations.Schema;

namespace MyShop.Models
{
    public class Perchase
    {
        public int Id { get; set; }
        [ForeignKey("Bicycle")]
        public int BicycleId { get; set; } //FK
        public Bicycle Bicycle { get; set; } //Navigation Property
        public int? Quantity { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? Total { get; set; }
    }
}