namespace DemoRounting.Dto
{
    public abstract class EmployeeForManipulationDto
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Employee name is a required field.")]
        [System.ComponentModel.DataAnnotations.StringLength(30, ErrorMessage = "Maximum length for the Name is 30 characters.")]
        public string Name { get; set; }

        [System.ComponentModel.DataAnnotations.Range(18, int.MaxValue, ErrorMessage = "Age is required and it can't be lower than 18")]
        public int Age { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Position is a required field.")]
        [System.ComponentModel.DataAnnotations.StringLength(20, ErrorMessage = "Maximum length for the Position is 20 characters.")]
        public string Position { get; set; }
    }
}
