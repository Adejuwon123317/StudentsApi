using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace StudentsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        [HttpGet("Admin-report")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminReport()
        {
            //this is a placeholder implementation for the admin report.
            var reportData = new
            {
                TotalStudents = 1500,
                ActiveCourses = 45,
                EnrollmentRate = "85%"
            };
            return Ok(reportData);
        }

        [HttpGet("Student-report")]
        [Authorize(Roles = "Student")]
        public IActionResult GetStudentReport()
        {
            //this is a placeholder implementation for the admin report.
            var reportData = new
            {
                CompletedCourses = 5,
                CurrentGpa = 4.8,
                UpcomingExams = 2
            };
            return Ok(reportData);
        }
        [HttpGet("General-report")]
        [Authorize(Roles = "Student,Admin")]

        public IActionResult GetGeneralReport()
        {
            //this is a placeholder implementation for the general report.
            var reportData = new
            {
                Announcements = 3,
                EventsThisMonth = 4,
                NewCoursesAvailable = 2
            };
            return Ok(reportData);
        }
    }
}
