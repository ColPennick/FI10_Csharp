using DatenbankBeziehungen.Data;
using DatenbankBeziehungen.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace DatenbankBeziehungen.Data.Service
{
    public class TeacherService
    {
        private readonly ApplicationDbContext _context;

        public TeacherService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Teacher>> GetTeachers()
        {
            return await _context.Teachers.ToListAsync();
        }

    }
}
