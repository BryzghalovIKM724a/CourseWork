using System.ComponentModel.DataAnnotations;

namespace CourseWork.Core.DTOs
{
    public class NoiseMeasurementInputDto
    {
        [Required(ErrorMessage = "Введіть рівень шуму")]
        [Range(0.0, 140.0, ErrorMessage = "Введіть значення від 0 до 140 дБ")]
        public double? LevelDb { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Оберіть пристрій")]
        public int DeviceId { get; set; }
    }
}