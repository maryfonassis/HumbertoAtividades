using System;
using System.Collections.Generic;
using System.Text;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Services
{
    public interface ITeacherService
    {
        Task<List<Teacher>> GetTeachers();
        Task<Teacher?> GetTeacherById(int id);
        Task<Teacher> AddTeacher(Teacher teacher);
        Task<bool> UpdateTeacher(Teacher teacher);
        Task<bool> DeleteTeacher(int id);
    }
}
