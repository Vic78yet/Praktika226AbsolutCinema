using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CInema.Models
{
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketId { get; set; }

        [Required]
        public int HallId { get; set; }

        [Required]
        public int SessionId { get; set; }

        // Навигационные свойства
        [ForeignKey("HallId")]
        public virtual Hall Hall { get; set; }

        public virtual ICollection<Film> Films { get; set; }

        public Ticket()
        {
            Films = new List<Film>();
        }
    }
}
