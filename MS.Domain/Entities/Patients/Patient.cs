using MS.Domain.Common;
using MS.Domain.Entities.Appointments;

namespace MS.Domain.Entities.Patients;

public class Patient(string fullName, string phoneNumber) : BaseEntity<int>
{
    public string FullName { get; private set; } = fullName;
    public string PhoneNumber { get; private set; } = phoneNumber;
    public List<Appointment> Appointments { get; set; }

    public void Update(string fullName, string phoneNumber)
    {
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}
