using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace snakeGuardBackend.Models
{
    [Table("tbl_catcher_doc")]
    public class TblCatcherDoc
    {
        [Key]
        public int docid { get; set; }

        public int cid { get; set; }

        public string? idproof { get; set; }

        public string? certificate { get; set; }
    }
}