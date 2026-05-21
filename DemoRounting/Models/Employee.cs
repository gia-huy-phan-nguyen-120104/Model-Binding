namespace DemoRounting.Models
{
    public class Employee
    {
        [System.ComponentModel.DataAnnotations.Schema.Column("EmployeeId")]
        public Guid Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Employee name is a required field.")]
        [System.ComponentModel.DataAnnotations.StringLength(30, ErrorMessage = "Maximum length for the Name is 30 characters.")]
        public string Name { get; set; }

        [System.ComponentModel.DataAnnotations.Range(18, int.MaxValue, ErrorMessage = "Age is required and it can't be lower than 18")]
        public int Age { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Position is a required field.")]
        [System.ComponentModel.DataAnnotations.StringLength(50, ErrorMessage = "Maximum length for the Position is 50 characters.")]
        public string Position { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.ForeignKey(nameof(Company))]
        public Guid CompanyId { get; set; }

        public Company Company { get; set; }
    }
}
