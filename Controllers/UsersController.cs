using Microsoft.AspNetCore.Mvc;

namespace webapi.Controllers
{

        [ApiController]
        [Route("api/[controller]")]
        public class UsersController : ControllerBase
        {
            private readonly AppDbContext _context;

            public UsersController(AppDbContext context)
            {
                _context = context;
            }

            [HttpGet]
            public IActionResult GetUsers()
            {
                return Ok(_context.Users.ToList());
            }




        [HttpPost]
        public IActionResult AddUser([FromBody] User newUser)
        {
            if (newUser == null) // Check if data is missing
            {
                return BadRequest("User data is required.");
            }
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == newUser.Email);

            if (existingUser != null)
            {
                return Conflict("A user with this email already exists."); // HTTP 409
            }
            _context.Users.Add(newUser); // Add new user to DbContext
            _context.SaveChanges(); // Commit changes to the database

            // Returns 201 Created with the location of the new user
            return CreatedAtAction(nameof(GetUsers), new { id = newUser.Id }, newUser);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var existingUser = _context.Users.Find(id);
            if (existingUser == null)
            {
                return NotFound("USER NOT FOUND");
                
            }
            _context.Users.Remove(existingUser);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User Updateduser)
        {
            if (Updateduser == null)
            {
                return BadRequest("user data is required");
                
            }
            var existingUser = _context.Users.Find(id);
            if (existingUser == null)
            {
                return NotFound("user not found");
            }
            existingUser.Name = Updateduser.Name;
            existingUser.Email = Updateduser.Email;

            //save changes
            _context.SaveChanges();
                return Ok(existingUser);


        }



    }
}


    



