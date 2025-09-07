using System.ComponentModel.DataAnnotations;

namespace VISApp.Models
{
    public class Voter
    {
        [Key]
        public int VoterId { get; set; }
        [Required]
        [StringLength(75, ErrorMessage = "Name Length should be less than 76")]
        [Display(Name = "VoterName")]
        public string VoterName { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date Of Birth (mm/yy/dddd)")]
        public DateTime Dob { get; set; }
        [Required]
        [StringLength(6,ErrorMessage ="Gender Length should be less than 7")]
        public string Gender { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string EmailId { get; set; }
        [Required]
        public string MobileNumber    { get; set; }

    }
}
