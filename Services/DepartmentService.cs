using CRMBackend.Data;
using CRMBackend.DTOs;
using CRMBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace CRMBackend.Services
{
    public class DepartmentService
    {
        private readonly CRMDbContext _context;

        public DepartmentService(CRMDbContext context)
        {
            _context = context;
        }

        public async Task<List<Departmentmaster>> GetDepartmentsAsync(int pageNumber)
        {
            return await _context.Departmentmasters
                .OrderBy(d => d.Departmentname) // ✅ property name matches model
                .Skip((pageNumber - 1) * 50)
                .Take(50)
                .ToListAsync();
        }

        public async Task<Departmentmaster?> GetByIdAsync(Guid id)
        {
            return await _context.Departmentmasters.FindAsync(id);
        }

        public async Task<Departmentmaster> CreateAsync(Departmentmaster dept)
        {
            dept.Departmentid = Guid.NewGuid();
            dept.Createdat = DateTime.UtcNow; // ✅ matches model casing
            _context.Departmentmasters.Add(dept);
            await _context.SaveChangesAsync();
            return dept;
        }

        //public async Task<bool> UpdateAsync(Guid id, DepartmentDTO updated)
        //{
        //    var existing = await _context.Departmentmasters.FindAsync(id);
        //    if (existing == null) return false;

        //    _context.Entry(existing).CurrentValues.SetValues(updated);
        //    await _context.SaveChangesAsync();
        //    return true;
        //}

        public async Task<bool> UpdateAsync(Guid id, DepartmentDTO dto)
        {
            var existing = await _context.Departmentmasters.FindAsync(id);
            if (existing == null)
                return false;

            // Map fields from dto to entity
            existing.Departmentname = dto.DepartmentName;
            existing.Departmentno = dto.DepartmentNo;
            existing.Departmenttype = dto.DepartmentType;
            existing.Parentdepartmentid = dto.ParentDepartmentId;
            existing.Departmentidentification = dto.DepartmentIdentification;
            existing.Modifyby = dto.ModifyBy;
            existing.Modifydate = dto.ModifyDate;
            existing.Modifyat = dto.ModifyAt;
            existing.Createdby = dto.CreatedBy;
            existing.Createdat = dto.CreatedAt;

            _context.Departmentmasters.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> DeleteAsync(Guid id)
        {
            var dept = await _context.Departmentmasters.FindAsync(id);
            if (dept == null) return false;

            _context.Departmentmasters.Remove(dept);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
