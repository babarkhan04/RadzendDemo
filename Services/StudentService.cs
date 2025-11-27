using Microsoft.EntityFrameworkCore;
using RadzendDemo.Data;
using RadzendDemo.Models;
using RadzendDemo.Services.Interfaces;

namespace RadzendDemo.Services
{
    public class StudentService: IStudentService
    {
        private readonly ApplicationDbContext _context;
        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Students>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task AddAsync(Students student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }
    }
}
