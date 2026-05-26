using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using snakeGuardBackend.Data;
using snakeGuardBackend.DTOs;
using snakeGuardBackend.Models;
using System.Globalization;

namespace snakeGuardBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class userController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public userController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet("getAllHospitals")]
        public async Task<IActionResult> GetAllHospitals()
        {
            var hospitals = await _context.tbl_hospital_dtl
                .AsNoTracking()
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

            if (hospitals.Count == 0)
            {
                return Ok(new
                {
                    success = false,
                    message = "No hospitals found"
                });
            }

            return Ok(new
            {
                success = true,
                data = hospitals
            });
        }


        [HttpGet("getAllCatchers")]
        public async Task<IActionResult> GetAllCatchers()
        {
            var catchers = await _context.tbl_auth
                .AsNoTracking()
                .Where(x => x.utype == "CATCHER")
                .Select(auth => new
                {
                    catcherid = auth.uid,
                    name = auth.name,
                    email = auth.email,
                    phone = auth.phone,
                    address = auth.address,
                    status = auth.status,
                    regdate = auth.regdate,

                    // location + availability
                    lat = _context.tbl_catcher_status
                        .Where(s => s.cid == auth.uid)
                        .Select(s => s.lat)
                        .FirstOrDefault(),

                    longitude = _context.tbl_catcher_status
                        .Where(s => s.cid == auth.uid)
                        .Select(s => s.@long)
                        .FirstOrDefault(),

                    availability = _context.tbl_catcher_status
                        .Where(s => s.cid == auth.uid)
                        .Select(s => s.availability)
                        .FirstOrDefault() ?? "OFFLINE",

                    // ✅ documents
                    idproof = _context.tbl_catcher_doc
                        .Where(d => d.cid == auth.uid)
                        .Select(d => d.idproof)
                        .FirstOrDefault(),

                    certificate = _context.tbl_catcher_doc
                        .Where(d => d.cid == auth.uid)
                        .Select(d => d.certificate)
                        .FirstOrDefault()
                })
                .ToListAsync();

            if (catchers.Count == 0)
            {
                return Ok(new
                {
                    success = false,
                    message = "No catchers found"
                });
            }

            return Ok(new
            {
                success = true,
                data = catchers
            });
        }


        [HttpPost("scheduleRescue")]
        public async Task<IActionResult> ScheduleRescue(ScheduleRescueRequest req)
        {
            try
            {
                DateTime parsedDate = DateTime.ParseExact(
                    req.bookingdate,
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture
                );

                // =========================
                // CHECK EXISTING BOOKING
                // =========================
                var existingBooking = await _context.tbl_rescue
                    .Where(r =>
                        r.cid == req.cid &&
                        r.uid == req.uid &&
                        r.bookingdate == parsedDate
                    )
                    .FirstOrDefaultAsync();

                if (existingBooking != null)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "You already have a booking on this date"
                    });
                }

                TblRescue rescue = new TblRescue
                {
                    uid = req.uid,
                    cid = req.cid,
                    location = req.location,
                    siteimg = req.siteimg,
                    bookingdate = parsedDate,
                    bookingtime = req.bookingTime,
                    snakename = req.snakename,
                    reqdt = DateTime.Now,
                    contactnumber = req.contactnumber,
                    status = "PENDING"
                };

                _context.tbl_rescue.Add(rescue);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Rescue scheduled successfully",
                    rescueid = rescue.rid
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



        [HttpGet("myRescueRequests")]
        public async Task<IActionResult> MyRescueRequests(int uid)
        {
            try
            {
                var data = await _context.tbl_rescue
                    .AsNoTracking()
                    .Where(x => x.uid == uid)
                    .Select(x => new
                    {
                        rescueid = x.rid,
                        uid = x.uid,
                        cid = x.cid,

                        // Catcher details using cid
                        catchername = _context.tbl_auth
                            .Where(c => c.uid == x.cid)
                            .Select(c => c.name)
                            .FirstOrDefault(),

                        catcherphone = _context.tbl_auth
                            .Where(c => c.uid == x.cid)
                            .Select(c => c.phone)
                            .FirstOrDefault(),

                        location = x.location,
                        siteimg = x.siteimg,
                        bookingdate = x.bookingdate,
                        bookingtime = x.bookingtime,
                        snakename = x.snakename,
                        reqdt = x.reqdt,
                        status = x.status
                    })
                    .OrderByDescending(x => x.reqdt)
                    .ToListAsync();

                if (data.Count == 0)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "No rescue requests found"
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





    }
}