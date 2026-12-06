using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;

[ApiController]
[Route("api/[controller]")]
public class TeacherController : ControllerBase
{
    private readonly ITeacherService _teacherservice;

    public TeacherController(ITeacherService teacherservice)
    {
        _teacherservice = teacherservice;
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _teacherservice.GetTeachers());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var teacher = await _teacherservice.GetTeacherById(id);
        return teacher is null ? NotFound() : Ok(teacher);
    }

    [HttpPost]
    public async Task<IActionResult> Post(Teacher teacher)
    {
        var created = await _teacherservice.AddTeacher(teacher);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Teacher teacher)
    {
        teacher.Id = id;
        return await _teacherservice.UpdateTeacher(teacher) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await _teacherservice.DeleteTeacher(id) ? NoContent() : NotFound();
}