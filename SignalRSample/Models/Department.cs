using System.ComponentModel.DataAnnotations;

namespace SignalRLab01.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Department Name")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Department Code")]
        public string Code { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        [Display(Name = "Manager Name")]
        public string ManagerName { get; set; }
    }
}
