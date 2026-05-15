using Microsoft.AspNetCore.Mvc;
using StudentRegistrationApi.Models;

namespace StudentRegistrationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentInfoController : ControllerBase
    {
        private readonly AppStudentContext _context;

        public StudentInfoController(AppStudentContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.Users.ToList();
            return Ok(users);
        }

        // POST (Insert)
        [HttpPost]
        public IActionResult AddUser(StudentInfo user)
        {
            if (user == null)
            {
                return BadRequest("User data is null");
            }
            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok(user);
        }

        // PUT (Update)
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id,StudentInfo user)
        {
            var existingUser = _context.Users.Find(id);
            if (existingUser == null)
            {
                return NotFound("User not found");
            }
            existingUser.name = user.name;
            existingUser.address = user.address;
            existingUser.gender = user.gender;
            existingUser.emil = user.emil;
            existingUser.course = user.course;
            existingUser.department = user.department;
            _context.SaveChanges();
            return Ok(existingUser);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound("User not found");
            }
            _context.Users.Remove(user);
            _context.SaveChanges();
            return Ok("User deleted successfully");
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound("User not found");
            }
            return Ok(user);
        }
    }
}
