using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Event_Booking_Application.Data;
using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Models.Entities;

namespace Event_Booking_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public UsersController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public ActionResult GetAllUsers()
        {
            var allUsers = dbContext.Users.ToList();
            return Ok(allUsers);
        }
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetUserById(int id)
        {
            var fetchedUser = dbContext.Users.Find(id);
            if (fetchedUser == null)
            {
                return NotFound();
            }
            return Ok(fetchedUser);
        }
        [HttpPost]
        public IActionResult AddUser([FromBody] AddUsersDto addUsersDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = new User
            {
                FirstName = addUsersDto.FirstName,
                LastName = addUsersDto.LastName,
                Email = addUsersDto.Email,
                PhoneNumber = addUsersDto.PhoneNumber
            };
            dbContext.Users.Add(user);
            dbContext.SaveChanges();
            return Ok(user);
        }
        [HttpPut]
        [Route("{Email}")]
       public IActionResult UpdateUser(string Email, [FromBody] UpdateBookingDto updateUsersDto)
        {
            var existingUser = dbContext.Users
                .FirstOrDefault(u => u.Email == Email);

            if (existingUser == null)
            {
                return NotFound("Email Not Found, Please Enter a valid email");

            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            existingUser.FirstName = updateUsersDto.FirstName;
            existingUser.LastName = updateUsersDto.LastName;
            existingUser.Email = updateUsersDto.Email;
            existingUser.PhoneNumber = updateUsersDto.PhoneNumber;
            dbContext.Users.Update(existingUser);
            dbContext.SaveChanges();
            return Ok("you have successfully Updated your details");
        }
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteUser(int id)
        {
            var existingUser = dbContext.Users.Find(id);
            if (existingUser == null)
            {
                return NotFound("Email Not Found, Please Enter a valid email");
            }
            dbContext.Users.Remove(existingUser);
            dbContext.SaveChanges();
            return Ok("User deleted successfully");
        }
    }
   

}
