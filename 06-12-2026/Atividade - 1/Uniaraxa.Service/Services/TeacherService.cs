using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Service.Services;

public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _repository;

    public TeacherService(ITeacherRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Teacher>> GetTeachers() => _repository.GetAllAsync();

    public Task<Teacher?> GetTeacherById(int id) => _repository.GetByIdAsync(id);

    public Task<Teacher> AddTeacher(Teacher teacher) => _repository.AddAsync(teacher);

    public Task<bool> UpdateTeacher(Teacher teacher) => _repository.UpdateAsync(teacher);

    public Task<bool> DeleteTeacher(int id) => _repository.DeleteAsync(id);
}