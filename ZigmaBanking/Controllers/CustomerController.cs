using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using System.Threading.Tasks;

using System.Linq;

using ZigmaBanking.Data;

namespace ZigmaBanking.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class CustomerController : ControllerBase

    {

        private readonly ZigmaDbContext _context;

        public CustomerController(ZigmaDbContext context)

        {

            _context = context;

        }

        

        [HttpGet("{id}/dashboard")]

        public async Task<IActionResult> GetDashboard(int id)

        {

            var customer = await _context.Customers

                .Include(c => c.Accounts)  

                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)

                return NotFound("Customer not found");

            var dashboard = new

            {

                customerId = customer.CustomerId,

                fullName = customer.FullName,

                email = customer.Email,

                phone = customer.Phone,

                lastLogin = customer.LastLogin,

                crn = customer.CRN,

                accounts = customer.Accounts.Select(a => new

                {

                    accountNumber = a.AccountNumber,

                    branchName = a.BranchName,

                    balance = a.Balance,

                    type = a.Type,

                    accountName = a.AccountName,

                    description = a.Description

                })

            };

            return Ok(dashboard);

        }

    }

}
