using System.ComponentModel.DataAnnotations;

namespace CourseWork.Core.DTOs
{
    public class DeviceInputDto
    {
        [Required(ErrorMessage = "Введіть назву пристрою")]
        public string Name { get; set; } = string.Empty;
    }
}