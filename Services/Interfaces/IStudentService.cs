using RadzendDemo.Models;
using RadzendDemo.Modules;

namespace RadzendDemo.Services.Interfaces
{
    public interface IStudentService
    {
        Task AddAsync(Students student);
        Task<List<Students>> GetAllAsync();
    }
}
