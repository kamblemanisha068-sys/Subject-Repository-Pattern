using SSC_subjects.Models;

namespace SSC_subjects.Repository
{
    public interface ISubject
    {
        Task<List<Subject>> GetAllAsync();
        Task<Subject> GetByIdAsync(int id);
        Task<Subject> AddAsync(Subject sub);
        Task<Subject> UpdateAsync(int id, Subject sub);
        Task<Subject> DeleteAsync(int id);
    }
}
