using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("api/memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("/memberlesson/assignLesson")]
        public async Task<IActionResult> AssignLesson(AssignLessonDto assignLessonDto)
        {
            try
            {
                var member = await _context.Members.FindAsync(assignLessonDto.MemberId);
                var lesson = await _context.Lessons.FindAsync(assignLessonDto.LessonId);
                if (member == null || lesson == null) { return StatusCode(404, new { message = "Sikertelen összerendelés. Hibás azonosító", result = (object?)null }); }
                var exists = await _context.Members.Where(m => m.Id == assignLessonDto.MemberId).SelectMany(m => m.Lessons).AnyAsync(l => l.Id == assignLessonDto.LessonId);
                if (exists) return StatusCode(409, new { message = "Sikertelen összerendelés. Már létező összerendelés", result = (object?)null });
                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { message = "Sikeres összerendelés.", result = new { memberId = member.Id, lessonId = lesson.Id } });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new
                {
                    message = "Sikertelen művelet: " + exception.Message,
                    result = (object?)null
                });
            }
        }

        [HttpDelete("/memberlesson/deleteLesson")]
        public async Task<IActionResult> DeleteLesson(AssignLessonDto dto)
        {
            try
            {
                var member = await _context.Members .Include(m => m.Lessons) .FirstOrDefaultAsync(m => m.Id == dto.MemberId);
                var lesson = await _context.Lessons.FindAsync(dto.LessonId);
                if (member == null || lesson == null) { return StatusCode(404, new { message = "Sikertelen törlés. Hibás azonosító.", result = (object?)null }); }
                var exists = await _context.Members.Where(m => m.Id == dto.MemberId).SelectMany(m => m.Lessons).AnyAsync(l => l.Id == dto.LessonId);
                if (!exists) { return StatusCode(409, new { message = "Sikertelen törlés. Nem létező összerendelés.", result = (object?)null }); }
                member.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { message = "Sikeres törlés.", result = new { memberId = member.Id, lessonId = lesson.Id } });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new
                {
                    message = "Sikertelen művelet: " + exception.Message,
                    result = (object?)null
                });
            }
        }

        [HttpGet("/memberlesson/allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members.Include(m => m.Lessons).ToListAsync();
                return StatusCode(200, new { message = "Sikeres lekérdezés", result = members });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new
                {
                    message = "Sikertelen művelet: " + exception.Message,
                    result = (object?)null
                });
            }
        }

        [HttpGet("/memberlesson/memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons(Guid id)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == id);
                if (member == null) { return StatusCode(404, new { message = "Sikertelen lekérdezés, a tag nem található", result = (object?)null }); }
                return StatusCode(200, new { message = "Sikeres lekérdezés", result = member });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new
                {
                    message = "Sikertelen művelet: " + exception.Message,
                    result = (object?)null
                });
            }
        }
    }
}
