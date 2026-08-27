using ESOP.Models;

namespace ESOP.Services
{ 
    public interface IStaffService
    {
        Staff AddStaff(Staff staff);
        IEnumerable<Staff> GetAllStaff();
        Staff? GetStaffById(int id);
        bool UpdateStaff(int id, Staff updatedStaff);
        bool DeleteStaff(int id);
    }
}
