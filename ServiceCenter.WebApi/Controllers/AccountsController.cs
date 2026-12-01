using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCenter.DAL;
using ServiceCenter.DAL.Models;

namespace ServiceCenter.WebApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly RepairServiceContext _context;

        public AccountsController(RepairServiceContext context)
        {
            _context=context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Account>>> GetAccountsAsync()
        {
            var accounts = await _context.Accounts.OrderBy(a => a.Id)
                                                                 .Select(a => new { a.Id, a.Name, a.ParentId })
                                                                 .ToListAsync();
            return Ok(accounts);
        }
    }
}
