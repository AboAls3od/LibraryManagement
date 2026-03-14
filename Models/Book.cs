using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = "";

        [Required, StringLength(100)]
        public string Author { get; set; } = "";

        [Required, StringLength(100)]
        public string ISBN { get; set; } = "";

        [Required, StringLength(100)]
        public string Category { get; set; } = "";

        public int Year { get; set; } = DateTime.Now.Year;

        public DateTime DateAdded { get; set; } = DateTime.Now;
    }
}
