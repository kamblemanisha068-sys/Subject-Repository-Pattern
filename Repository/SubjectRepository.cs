using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using SSC_subjects.Models;
using System.Reflection.Metadata.Ecma335;

namespace SSC_subjects.Repository
{
    public class SubjectRepository : ISubject


    {

        private readonly SscdbContext db;

        public SubjectRepository(SscdbContext context)
        {
            this.db = context;
        }
        public async Task<Subject> AddAsync(Subject sub)
        {
            await db.Subjects.AddAsync(sub);
            await db.SaveChangesAsync();
            return sub;
        }

        public async Task<Subject> DeleteAsync(int id)
        {
            var sub = await db.Subjects.FindAsync(id);
            if(sub != null)
            {
                db.Subjects.Remove(sub);
                await db.SaveChangesAsync();
            }
            return sub;
        }

        public async Task<List<Subject>> GetAllAsync()
        {
            return await db.Subjects.ToListAsync();
        }

        public async Task<Subject> GetByIdAsync(int id)
        {
            return await db.Subjects.FindAsync(id);
        }

        public async Task<Subject> UpdateAsync(int id, Subject sub)
        {
            var existing = await db.Subjects.FindAsync(id);
            if (existing == null)
            {
                return null;
            }
                

            
            db.Entry(existing).CurrentValues.SetValues(sub);

            await db.SaveChangesAsync();
            return existing;
        }
    }
}
