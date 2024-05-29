using DatenbankBeziehungen.Data;
using DatenbankBeziehungen.Data.Migrations;
using DatenbankBeziehungen.Data.Model;
using Microsoft.EntityFrameworkCore;
namespace DatenbankBeziehungen.Data.Service
{
    public class CourseService
    {
        private readonly ApplicationDbContext _context;
        public CourseService(ApplicationDbContext context) {
            _context = context;
        }

        public async Task<List<Course>> GetCourses()
        {
            return await _context.Courses.ToListAsync();
        }
    }
}
