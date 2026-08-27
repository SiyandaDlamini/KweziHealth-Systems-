using ESOP.Models;

namespace ESOP.Services
{
    public class StaffService : IStaffService
    {
        private readonly List<Staff> _staffMembers;
        private int _nextId;

        public StaffService()
        {
            _staffMembers = new List<Staff>();
            _nextId = 1;

            SeedData();
        }

        private void SeedData()
        {
            _staffMembers.Add(new Staff
            {
                Id = _nextId++,
                FirstName = "Siyanda",
                LastName = "Dlamini",
                Email = "siyanda.dlamini@kwezihealth.co.za",
                Department = "Cardiology",
                Role = "Senior Nurse",
                PhoneNumber = "082-123-4567",
                DateJoined = new DateTime(2023, 1, 15),
                IsActive = true
            });

            _staffMembers.Add(new Staff
            {
                Id = _nextId++,
                FirstName = "Lerato",
                LastName = "Dlamini",
                Email = "lerato.dlamini@kwezihealth.co.za",
                Department = "Pharmacy",
                Role = "Pharmacist",
                PhoneNumber = "083-987-6543",
                DateJoined = new DateTime(2022, 6, 10),
                IsActive = true
            });

            _staffMembers.Add(new Staff
            {
                Id = _nextId++,
                FirstName = "Mduduzi",
                LastName = "Nkosi",
                Email = "Mduduzi.nkosi@kwezihealth.co.za",
                Department = "Administration",
                Role = "HR Manager",
                PhoneNumber = "071-555-8899",
                DateJoined = new DateTime(2021, 3, 22),
                IsActive = true
            });
        }

        public Staff AddStaff(Staff staff)
        {
            if (string.IsNullOrWhiteSpace(staff.FirstName) || string.IsNullOrWhiteSpace(staff.LastName))
            {
                throw new ArgumentException("First name and last name are required.");
            }

            staff.Id = _nextId++;

            _staffMembers.Add(staff);

            return staff;
        }

        public IEnumerable<Staff> GetAllStaff()
        {
            return _staffMembers.ToList();
        }

        public Staff? GetStaffById(int id)
        {
            return _staffMembers.FirstOrDefault(s => s.Id == id);
        }

        public bool UpdateStaff(int id, Staff updatedStaff)
        {
            var existingStaff = GetStaffById(id);

            if (existingStaff == null)
            {
                return false; 
            }
            existingStaff.FirstName = updatedStaff.FirstName;
            existingStaff.LastName = updatedStaff.LastName;
            existingStaff.Email = updatedStaff.Email;
            existingStaff.Department = updatedStaff.Department;
            existingStaff.Role = updatedStaff.Role;
            existingStaff.PhoneNumber = updatedStaff.PhoneNumber;
            existingStaff.IsActive = updatedStaff.IsActive;

            return true;
        }

        public bool DeleteStaff(int id)
        {
            var staff = GetStaffById(id);

            if (staff == null)
            {
                return false; 
            }
            _staffMembers.Remove(staff);

            return true;
        }
    }
}
