using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace snakeGuardBackend.Models
{
    [Table("tbl_auth")]
    public class TblAuth
    {
        [Key]
        public int uid { get; set; }

        public string? email { get; set; }

        public string? password { get; set; }

        public string? name { get; set; }

        public string? address { get; set; }

        public string? phone { get; set; }

        public string? utype { get; set; }

        public string? status { get; set; }

        public DateTime regdate { get; set; }
    }
}