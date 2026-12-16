using System.ComponentModel.DataAnnotations;

namespace NewLifeHospital.DAL.Model
{
    public class PatientInfoDetail
    {
        [Key]
        public int RegistrationId {  get; set; }

        [Required]
        [StringLength(25)]
        public string PatientName {  get; set; }

        [Required]
        public int Age {  get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; }

        [Required]
        [StringLength(4)]
        public string BloodGroup { get; set; }

        [Required]
        [StringLength(10)]
        [Phone]
        public string ContactNumber { get; set; }

        [Required]
        [StringLength(30)]
        [EmailAddress]
        public string EmailId { get; set; }
    }
}
