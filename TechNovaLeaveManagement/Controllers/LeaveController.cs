using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechNovaLeaveManagement.Data;   
using TechNovaLeaveManagement.Models; 

namespace TechNovaLeaveManagement.Controllers
{
    public class LeaveController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public LeaveController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            var leaves = _context.Leaves
                .Include(l => l.Employee)
                .ToList();
            return View(leaves);
        }

        // Admin: Approve Leave
        [Authorize(Roles = "Admin")]
        public IActionResult Approve(int id)
        {
            var leave = _context.Leaves.Find(id);
            if (leave != null)
            {
                leave.Status = "Approved";
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        // Admin: Reject Leave
        [Authorize(Roles = "Admin")]
        public IActionResult Reject(int id)
        {
            var leave = _context.Leaves.Find(id);
            if (leave != null)
            {
                leave.Status = "Rejected";
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }


        [Authorize(Roles = "Employee")]
        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(LeaveModel leave)
        {
            var userId = _userManager.GetUserId(User);
            var employee = _context.Employees.FirstOrDefault(e => e.IdentityUserId == userId);

            if (employee == null) return Unauthorized();

            leave.EmployeeId = employee.EmployeeId; 
            leave.Status = "Pending";
            leave.CreatedDate = DateTime.Now;

            _context.Leaves.Add(leave);
            _context.SaveChanges();

            return RedirectToAction("MyLeaves");
        }

 
        [Authorize(Roles = "Employee")]
        public IActionResult MyLeaves()
        {
            var userId = _userManager.GetUserId(User);
            var leaves = _context.Leaves
                .Include(l => l.Employee)
                .Where(l => l.Employee.IdentityUserId == userId)
                .ToList();

            return View(leaves);
        }

        // Employee: Edit Leave (only if Pending)
        [Authorize(Roles = "Employee")]
        public IActionResult Edit(int id)
        {
            var leave = _context.Leaves.Find(id);
            var userId = _userManager.GetUserId(User);

            if (leave == null || leave.Employee.IdentityUserId != userId || leave.Status != "Pending")
                return Unauthorized();

            return View(leave);
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(LeaveModel leave)
        {
            var dbLeave = _context.Leaves.Find(leave.LeaveId);
            var userId = _userManager.GetUserId(User);

            if (dbLeave == null || dbLeave.Employee.IdentityUserId != userId || dbLeave.Status != "Pending")
                return Unauthorized();

            if (ModelState.IsValid)
            {
                dbLeave.LeaveType = leave.LeaveType;
                dbLeave.StartDate = leave.StartDate;
                dbLeave.EndDate = leave.EndDate;
                dbLeave.Reason = leave.Reason;
                _context.SaveChanges();
                return RedirectToAction("MyLeaves");
            }

            return View(leave);
        }

        
        [Authorize(Roles = "Employee")]
        public IActionResult Delete(int id)
        {
            var leave = _context.Leaves.Find(id);
            var userId = _userManager.GetUserId(User);

            if (leave == null || leave.Employee.IdentityUserId != userId || leave.Status != "Pending")
                return Unauthorized();

            _context.Leaves.Remove(leave);
            _context.SaveChanges();
            return RedirectToAction("MyLeaves");
        }
    }
}
