using System.ComponentModel.DataAnnotations;

namespace ApuestasDeportivasApp.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        
        [Required]
        [StringLength(256)]
        public string PasswordHash { get; set; }
        
        [Required]
        public string Role { get; set; }
    }
}