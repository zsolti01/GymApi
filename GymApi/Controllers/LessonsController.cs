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
                return BadRequest(exception.Message);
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
                return BadRequest(exception.Message);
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
                return BadRequest(exception.Message);
            }
        }
    }
}
