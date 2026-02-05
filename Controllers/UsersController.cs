using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using System.Collections.Generic;
using System.Linq;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static readonly List<User> users = new()
        {
            new User { Username = "alice", UserAge = 28 },
            new User { Username = "bob", UserAge = 35 }
        };

        // Helper validation (keeps code clean)
        private IActionResult? ValidateUser(User user)
        {
            if (user == null)
                return BadRequest(new { error = "Request body is required." });

            if (string.IsNullOrWhiteSpace(user.Username))
                return BadRequest(new { error = "Username is required." });

            if (user.UserAge < 0 || user.UserAge > 120)
                return BadRequest(new { error = "UserAge must be between 0 and 120." });

            return null; // valid
        }

        // CREATE
        [HttpPost]
        public IActionResult CreateUser([FromBody] User newUser)
        {
            var validationError = ValidateUser(newUser);
            if (validationError != null) return validationError;

            if (users.Any(u => u.Username == newUser.Username))
                return Conflict(new { error = "Username already exists." });

            users.Add(newUser);

            return CreatedAtAction(nameof(GetUser), new { username = newUser.Username }, newUser);
        }

        // READ ALL (light performance/safety improvement)
        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(users.ToList()); // return a copy
        }

        // READ SINGLE
        [HttpGet("{username}")]
        public IActionResult GetUser(string username)
        {
            var user = users.FirstOrDefault(u => u.Username == username);
            return user is not null
                ? Ok(user)
                : NotFound(new { error = "User not found." });
        }

        // UPDATE
        [HttpPut("{username}")]
        public IActionResult UpdateUser(string username, [FromBody] User updatedUser)
        {
            var validationError = ValidateUser(updatedUser);
            if (validationError != null) return validationError;

            var user = users.FirstOrDefault(u => u.Username == username);
            if (user is null) return NotFound(new { error = "User not found." });

            // If username changes, ensure it's not taken
            if (updatedUser.Username != username && users.Any(u => u.Username == updatedUser.Username))
                return Conflict(new { error = "New username already exists." });

            user.Username = updatedUser.Username;
            user.UserAge = updatedUser.UserAge;

            return NoContent(); // RESTful update response
        }

        // DELETE
        [HttpDelete("{username}")]
        public IActionResult DeleteUser(string username)
        {
            var user = users.FirstOrDefault(u => u.Username == username);
            if (user is null) return NotFound(new { error = "User not found." });

            users.Remove(user);
            return NoContent();
        }
    }
}
