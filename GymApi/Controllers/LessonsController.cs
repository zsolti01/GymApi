using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Resources;

namespace GymApi.Controllers
{
    [Route("api/lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("/lessons/newLesson")]
        public async Task<object> NewLesson([FromBody] NewLessonDto newLessonDto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newLessonDto.Name,
                    Trainer = newLessonDto.Trainer,
                    DurationMinutes = newLessonDto.DurationMinutes,
                    Level = newLessonDto.Level,
                    RegTime = DateTime.Now
                };

                if (lesson is not null)
                {
                    await _context.Lessons.AddAsync(lesson);
                    await _context.SaveChangesAsync();
                    return StatusCode(201, new { message = "Sikeres felvétel!", result = lesson });
                }
                return StatusCode(400, new { message = "Sikertelen felvétel!", result = lesson });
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

        [HttpGet("/lessons/allLesson")]
        public async Task<IActionResult> GetAllLesson()
        {
            try
            {
                var lesson = await _context.Lessons.ToListAsync();
                if (lesson is not null) return StatusCode(200, new { message = "Sikeres lekérdezés", result = lesson });
                else return StatusCode(404, new { message = "Sikertelen lekérdezés", result = lesson });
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

        [HttpGet("/lessons/byId")]
        public async Task<IActionResult> GetById([FromQuery] Guid Id)
        {
            try
            {
                var lesson = await _context.Lessons.SingleOrDefaultAsync(l => l.Id == Id);
                if (lesson != null) return StatusCode(200, new { message = "Sikeres lekérdezés", result = lesson });
                else return StatusCode(404, new { message = "Sikertelen lekérdezés", result = lesson });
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

        [HttpPut("/lessons/update")]
        public async Task<IActionResult> Update([FromQuery] Guid id, UpdateLessonDto updateLessonDto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson is not null)
                {
                    lesson.Name = updateLessonDto.Name;
                    lesson.Trainer = updateLessonDto.Trainer;
                    lesson.DurationMinutes = updateLessonDto.DurationMinutes;
                    lesson.Level = updateLessonDto.Level;
                    _context.Lessons.Update(lesson);
                    await _context.SaveChangesAsync();
                    return StatusCode(200, new { message = "Sikeres frissítés", result = lesson });
                }
                return StatusCode(404, new { message = "Sikertelen frissítés", result = lesson });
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

        [HttpDelete("/lessons/deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);
                if (lesson is not null)
                {
                    _context.Lessons.Remove(lesson);
                    await _context.SaveChangesAsync();
                    return StatusCode(200, new { message = "Sikeres törlés", result = lesson });
                }
                return StatusCode(404, new { message = "Sikertelen törlés", result = lesson });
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
