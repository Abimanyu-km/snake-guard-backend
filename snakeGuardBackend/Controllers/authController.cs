using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using snakeGuardBackend.Data;
using snakeGuardBackend.DTO.Requests;
using snakeGuardBackend.Models;

namespace snakeGuardBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class authController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public authController(ApplicationDbContext context)
        {
            _context = context;
        }

        // REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest req)
        {
            try
            {
                // Check existing email
                var existingUser = await _context.tbl_auth
                    .FirstOrDefaultAsync(x => x.email == req.email);

                if (existingUser != null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Email already exists"
                    });
                }

                // Set status based on user type
                string status = "0";

                if (req.utype == "ADMIN" || req.utype == "USER")
                {
                    status = "1";
                }
                else if (req.utype == "CATCHER")
                {
                    status = "0";
                }

                // Add to tbl_auth
                TblAuth auth = new TblAuth
                {
                    email = req.email,
                    password = req.password,
                    name = req.name,
                    address = req.address,
                    phone = req.phone,
                    utype = req.utype,
                    status = status,
                    regdate = DateTime.Now
                };

                _context.tbl_auth.Add(auth);

                await _context.SaveChangesAsync();

                // If catcher, add documents
                if (req.utype == "CATCHER")
                {
                    TblCatcherDoc doc = new TblCatcherDoc
                    {
                        cid = auth.uid,
                        idproof = req.idproof,
                        certificate = req.certificate
                    };

                    _context.tbl_catcher_doc.Add(doc);

                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    success = true,
                    message = "Registration successful",
                    userid = auth.uid
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest req)
        {
            try
            {
                var user = await _context.tbl_auth.FirstOrDefaultAsync(x =>
                    x.email == req.email &&
                    x.password == req.password);

                if (user == null)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Invalid email or password"
                    });
                }

                if (user.status == "0")
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Inactive account. Please wait for admin approval."
                    });
                }

                return Ok(new
                {
                    success = true,
                    userid = user.uid,
                    name = user.name,
                    usertype=user.utype
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }





        // GET ALL USERS
        [HttpGet("getallusers")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _context.tbl_auth
                    .Select(x => new
                    {
                        userid = x.uid,
                        email = x.email,
                        name = x.name,
                        address = x.address,
                        phone = x.phone,
                        utype = x.utype,
                        status = x.status,
                        regdate = x.regdate,
                        password=x.password
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    data = users
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }




    }
}