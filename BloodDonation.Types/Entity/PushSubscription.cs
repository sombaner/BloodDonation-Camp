using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BloodDonation.Types.Entity
{
    [Table("PushSubscriptions")]
    public class PushSubscription
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [ForeignKey("Username")]
        public User User { get; set; }

        [Required]
        public string Endpoint { get; set; }

        [Required]
        public string P256DH { get; set; }

        [Required]
        public string Auth { get; set; }
    }
}
