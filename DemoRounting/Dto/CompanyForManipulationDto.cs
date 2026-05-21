namespace DemoRounting.Dto
{
    public abstract class CompanyForManipulationDto
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Company name is a required field.")]
        [System.ComponentModel.DataAnnotations.StringLength(60, ErrorMessage = "Maximum length for the Name is 60 characters.")]
        public string Name { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Company address is a required field.")]
        [System.ComponentModel.DataAnnotations.StringLength(60, ErrorMessage = "Maximum length for the Address is 60 characters.")]
        public string Address { get; set; }

        public string Country { get; set; }
    }
}
