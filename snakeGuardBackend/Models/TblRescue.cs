using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace snakeGuardBackend.Models

{
    [Table("tbl_rescue")]
    public class TblRescue
    {
        [Key]
        public int rid { get; set; }

        public int uid { get; set; }

        public int cid { get; set; }

        public string? location { get; set; }

        public string? siteimg { get; set; }

        public DateTime bookingdate { get; set; }

        public string? bookingtime { get; set; }

        public string? snakename { get; set; }

        public DateTime reqdt { get; set; }

        public string? contactnumber { get; set; }

        public string? status { get; set; }
    }
}