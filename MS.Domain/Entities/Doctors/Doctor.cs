using MS.Domain.Common;
using MS.Domain.Entities.Appointments;
using MS.Domain.Entities.Schedules;

namespace MS.Domain.Entities.Doctors;

public class Doctor(string fullName, string specialty, int medicalSystemNumber) : BaseEntity<int>
{
    public string FullName { get; private set; } = fullName;
    public string Specialty { get; private set; } = specialty;
    public int MedicalSystemNumber { get; private set; } = medicalSystemNumber;
    public List<Schedule> Schedules { get; set; }
    public List<Appointment> Appointments { get; set; }

    public void Update(string fullName, string sepecialty, int medicalSystemNumber)
    {
        FullName = fullName;
        Specialty = sepecialty;
        MedicalSystemNumber = medicalSystemNumber;
    }
}
