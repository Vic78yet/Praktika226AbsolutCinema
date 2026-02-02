using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace CInema.Models
{
    public class Film
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FilmId { get; set; }

        [Required]
        [StringLength(255)]
        public string FilmName { get; set; }

        [StringLength(100)]
        public string FilmGenre { get; set; }

        public DateTime DateTime { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public int TicketId { get; set; }

        // Навигационные свойства
        [ForeignKey("TicketId")]
        public virtual Ticket Ticket { get; set; }
    }
}
