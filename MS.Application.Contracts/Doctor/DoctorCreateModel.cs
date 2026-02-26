using System.ComponentModel.DataAnnotations;

namespace MS.Application.Contracts.Doctor;

public class DoctorCreateModel
{
    [Required(ErrorMessage ="this field is required!")]
    [MaxLength(100)]
    public string FullName { get; set; }
    [Required(ErrorMessage = "this field is required!")]
    [MaxLength(150)]
    public string Specialty { get; set; }
    public int MedicalSystemNumber { get; set; }
}
