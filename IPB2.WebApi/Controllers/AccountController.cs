using IPB2.EFCore.Database.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPB2.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public AccountController()
        {
            _dbContext = new AppDbContext();
        }

        [HttpGet]
        public IActionResult GetAccount()
        {

            return Ok("GetAccount");
        }

        [HttpPost]
        public IActionResult CreateAccount()
        {
            return Ok("CreateAccount");
        }

        [HttpPut]
        public IActionResult UpsetAccount()
        {
            return Ok("UpsetAccount");
        }

        [HttpPatch]
        public IActionResult UpdateAccount() {
            return Ok("UpdateAccount");
        }

        [HttpDelete]
        public IActionResult DeleteAccount() { 
            return Ok("DeleteAccount");
        }
    }
}
