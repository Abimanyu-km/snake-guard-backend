using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using snakeGuardBackend.Data;
using snakeGuardBackend.DTOs;
using snakeGuardBackend.Models;

namespace snakeGuardBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class adminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public adminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL CATCHERS FOR VERIFICATION
        [HttpGet("getCatcherForVerify")]
        public async Task<IActionResult> GetCatcherForVerify()
        {
            try
            {
                var data = await (
                    from auth in _context.tbl_auth
                    join doc in _context.tbl_catcher_doc
                    on auth.uid equals doc.cid
                    where auth.utype == "CATCHER"
                    && auth.status == "0"
                    select new
                    {
                        catcherid = auth.uid,
                        email = auth.email,
                        name = auth.name,
                        address = auth.address,
                        phone = auth.phone,
                        utype = auth.utype,
                        status = auth.status,
                        regdate = auth.regdate,
                        idproof = doc.idproof,
                        certificate = doc.certificate
                    }
                ).ToListAsync();

                // No data found
                if (data.Count == 0)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No data found"
                    });
                }

                // Data found
                return Ok(new
                {
                    success = true,
                    data = data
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

        // VERIFY CATCHER
        [HttpPost("verifyCatcher")]
        public async Task<IActionResult> VerifyCatcher(VerifyCatcherRequest req)
        {
            try
            {
                var catcher = await _context.tbl_auth
                    .FirstOrDefaultAsync(x =>
                        x.uid == req.catcherid &&
                        x.utype == "CATCHER");

                if (catcher == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Catcher not found"
                    });
                }

                // Set status
                if (req.status == "1")
                {
                    catcher.status = "1";
                }
                else
                {
                    catcher.status = "0";
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Catcher verification updated"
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


        [HttpGet("getAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _context.tbl_auth
                    .Where(x => x.utype == "USER" || x.utype == "CATCHER")
                    .Select(x => new
                    {
                        userid = x.uid,
                        email = x.email,
                        name = x.name,
                        address = x.address,
                        phone = x.phone,
                        utype = x.utype,
                        status = x.status,
                        regdate = x.regdate
                    })
                    .ToListAsync();

                // No users found
                if (users.Count == 0)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No data found"
                    });
                }

                // Users found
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


        [HttpPost("addHospital")]
        public async Task<IActionResult> AddHospital(AddHospitalRequest req)
        {
            try
            {
                // Create hospital object
                TblHospitalDtl hospital = new TblHospitalDtl
                {
                    name = req.name,
                    image = req.image,
                    lat = req.lat,
                    @long = req.@long,
                    phone1 = req.phone1,
                    phone2 = req.phone2
                };

                // Add to database
                _context.tbl_hospital_dtl.Add(hospital);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Hospital added successfully",
                    hospitalid = hospital.hid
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


        [HttpGet("getAllHospitals")]
        public async Task<IActionResult> GetAllHospitals()
        {
            try
            {
                var hospitals = await _context.tbl_hospital_dtl
                    .Select(x => new
                    {
                        hospitalid = x.hid,
                        name = x.name,
                        image = x.image,
                        lat = x.lat,
                        longitude = x.@long,
                        phone1 = x.phone1,
                        phone2 = x.phone2
                    })
                    .ToListAsync();

                // No hospitals found
                if (hospitals.Count == 0)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No data found"
                    });
                }

                // Data found
                return Ok(new
                {
                    success = true,
                    data = hospitals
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


        [HttpGet("getAllRescueReports")]
        public async Task<IActionResult> GetAllRescueReports()
        {
            try
            {
                var data = await _context.tbl_rescue
                    .AsNoTracking()
                    .Select(r => new
                    {
                        rescueid = r.rid,
                        uid = r.uid,
                        cid = r.cid,

                        // ======================
                        // USER DETAILS
                        // ======================
                        username = _context.tbl_auth
                            .Where(u => u.uid == r.uid)
                            .Select(u => u.name)
                            .FirstOrDefault(),

                        userphone = _context.tbl_auth
                            .Where(u => u.uid == r.uid)
                            .Select(u => u.phone)
                            .FirstOrDefault(),

                        useraddress = _context.tbl_auth
                            .Where(u => u.uid == r.uid)
                            .Select(u => u.address)
                            .FirstOrDefault(),

                        // ======================
                        // CATCHER DETAILS
                        // ======================
                        catchername = _context.tbl_auth
                            .Where(c => c.uid == r.cid)
                            .Select(c => c.name)
                            .FirstOrDefault(),

                        catcherphone = _context.tbl_auth
                            .Where(c => c.uid == r.cid)
                            .Select(c => c.phone)
                            .FirstOrDefault(),

                        // ======================
                        // RESCUE DETAILS
                        // ======================
                        location = r.location,
                        siteimg = r.siteimg,
                        bookingdate = r.bookingdate,
                        bookingtime = r.bookingtime,
                        snakename = r.snakename,
                        reqdt = r.reqdt,
                        status = r.status
                    })
                    .OrderByDescending(x => x.reqdt)
                    .ToListAsync();

                if (data.Count == 0)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No rescue reports found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = data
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


        [HttpDelete("deleteHospital")]
        public async Task<IActionResult> DeleteHospital(int hospitalid)
        {
            try
            {
                // Find hospital by id
                var hospital = await _context.tbl_hospital_dtl
                    .FirstOrDefaultAsync(x => x.hid == hospitalid);

                // Hospital not found
                if (hospital == null)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Hospital not found"
                    });
                }

                // Remove hospital
                _context.tbl_hospital_dtl.Remove(hospital);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Hospital deleted successfully"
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