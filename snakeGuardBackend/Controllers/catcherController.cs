using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using snakeGuardBackend.Data;
using snakeGuardBackend.Models;
using snakeGuardBackend.DTOs;

namespace snakeGuardBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class catcherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public catcherController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("updateAvailability")]
        public async Task<IActionResult> UpdateAvailability(UpdateAvailabilityRequest req)
        {
            try
            {
                var existing = await _context.tbl_catcher_status
                    .FirstOrDefaultAsync(x => x.cid == req.cid);

                if (existing != null)
                {
                    existing.lat = req.lat;
                    existing.@long = req.@long;
                    existing.availability = req.availability;

                    _context.tbl_catcher_status.Update(existing);
                }
                else
                {
                    var newRecord = new TblCatcherStatus
                    {
                        cid = req.cid,
                        lat = req.lat,
                        @long = req.@long,
                        availability = req.availability
                    };

                    _context.tbl_catcher_status.Add(newRecord);
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = existing != null
                        ? "Availability updated successfully"
                        : "Availability created successfully"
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


        [HttpGet("getPendingRescueRequests")]
        public async Task<IActionResult> GetPendingRescueRequests(int cid)
        {
            try
            {
                var data = await _context.tbl_rescue
                    .AsNoTracking()
                    .Where(r => r.cid == cid && r.status == "PENDING")
                    .Select(r => new
                    {
                        rescueid = r.rid,
                        cid = r.cid,
                        uid = r.uid,

                        // Requester (USER) details
                        requestername = _context.tbl_auth
                            .Where(u => u.uid == r.uid)
                            .Select(u => u.name)
                            .FirstOrDefault(),

                        requesterphone = _context.tbl_auth
                            .Where(u => u.uid == r.uid)
                            .Select(u => u.phone)
                            .FirstOrDefault(),

                        requesteraddress = _context.tbl_auth
                            .Where(u => u.uid == r.uid)
                            .Select(u => u.address)
                            .FirstOrDefault(),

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
                        message = "No pending rescue requests"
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

        [HttpPost("updateRescueStatus")]
        public async Task<IActionResult> UpdateRescueStatus(UpdateRescueStatusRequest req)
        {
            try
            {
                var rescue = await _context.tbl_rescue
                    .FirstOrDefaultAsync(x => x.rid == req.rid);

                if (rescue == null)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Rescue request not found"
                    });
                }

                // Update status
                rescue.status = req.status;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Rescue status updated successfully"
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

        [HttpGet("getMyRescueReports")]
        public async Task<IActionResult> GetMyRescueReports(int cid)
        {
            try
            {
                var data = await _context.tbl_rescue
                    .AsNoTracking()
                    .Where(r => r.cid == cid )
                    .Select(r => new
                    {
                        rescueid = r.rid,
                        cid = r.cid,
                        uid = r.uid,

                        // Requester details
                        requestername = _context.tbl_auth
                            .Where(u => u.uid == r.uid)
                            .Select(u => u.name)
                            .FirstOrDefault(),

                        requesterphone = _context.tbl_auth
                            .Where(u => u.uid == r.uid)
                            .Select(u => u.phone)
                            .FirstOrDefault(),

                        requesteraddress = _context.tbl_auth
                            .Where(u => u.uid == r.uid)
                            .Select(u => u.address)
                            .FirstOrDefault(),

                        // Rescue details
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
                        message = "No approved rescue reports found"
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