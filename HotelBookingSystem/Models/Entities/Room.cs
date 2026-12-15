
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingSystem.Models.Entities
{
    public class Room
    {
        public int Id { get; set; }


        [Required]
        public int HotelId { get; set; }

        [ForeignKey(nameof(HotelId))]
        public Hotel Hotel { get; set; }

        [Required]
        [StringLength(20)]
        public string RoomNumber { get; set; }

        [Required]
        public RoomType RoomType { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerNight { get; set; }

        [Required]
        public int Capacity { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public enum RoomType
    {
        Standard = 1,
        AC = 2,
        NonAC = 3,
        Deluxe = 4,
        Suite = 5
    }
}
