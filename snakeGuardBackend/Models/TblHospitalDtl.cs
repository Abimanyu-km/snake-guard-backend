using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace snakeGuardBackend.Models
{
    [Table("tbl_hospital_dtl")]
    public class TblHospitalDtl
    {
        [Key]
        public int hid { get; set; }

        public string? name { get; set; }

        public string? image { get; set; }

        public decimal lat { get; set; }

        public decimal @long { get; set; }

        public string? phone1 { get; set; }

        public string? phone2 { get; set; }
    }
}