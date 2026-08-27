using ESOP.Models;
using ESOP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ESOP.Controllers
{
    /// Staff operations controller. Restricted exclusively to authenticated administrators.
    [Authorize]
    public class StaffController : Controller
    {
        private readonly IStaffService _staffService;

        public StaffController(IStaffService staffService)
        {
            _staffService = staffService;
        }

        /// READ: Displays all staff members in the system.
        [HttpGet]
        public IActionResult Index()
        {
            var staffList = _staffService.GetAllStaff();
            return View(staffList);
        }
        /// READ: Displays details for a single staff member.
        [HttpGet]
        public IActionResult Details(int id)
        {
            var staff = _staffService.GetStaffById(id);
            if (staff == null)
            {
                return NotFound();
            }
            return View(staff);
        }

        /// CREATE: Displays form to add a new staff member.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Staff());
        }

        /// CREATE: Processes new staff member creation.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Staff staff)
        {
            if (!ModelState.IsValid)
            {
                return View(staff);
            }

            try
            {
                _staffService.AddStaff(staff);
                TempData["SuccessMessage"] = $"Staff member {staff.FirstName} {staff.LastName} added successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(staff);
            }
        }

        /// UPDATE: Displays form to edit an existing staff member.
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var staff = _staffService.GetStaffById(id);
            if (staff == null)
            {
                return NotFound();
            }
            return View(staff);
        }

        /// UPDATE: Processes staff member modification.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Staff staff)
        {
            if (!ModelState.IsValid)
            {
                return View(staff);
            }

            bool success = _staffService.UpdateStaff(id, staff);
            if (!success)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = $"Staff member {staff.FirstName} {staff.LastName} updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        /// DELETE: Displays deletion confirmation view for a staff member.
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var staff = _staffService.GetStaffById(id);
            if (staff == null)
            {
                return NotFound();
            }
            return View(staff);
        }
        /// DELETE: Processes staff member deletion.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var staff = _staffService.GetStaffById(id);
            string name = staff != null ? $"{staff.FirstName} {staff.LastName}" : "Staff Member";

            bool success = _staffService.DeleteStaff(id);
            if (success)
            {
                TempData["SuccessMessage"] = $"{name} deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
