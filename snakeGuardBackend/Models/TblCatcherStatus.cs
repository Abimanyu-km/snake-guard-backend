using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace snakeGuardBackend.Models
{
    [Table("tbl_catcher_status")]
    public class TblCatcherStatus
    {
        [Key]
        public int sid { get; set; }

        public int cid { get; set; }

        public decimal lat { get; set; }

        public decimal @long { get; set; }

        public string? availability { get; set; }
    }
}