using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Wordle.Models
{
    public class Wordcs
    {
        public int Id { get; set; }
        public string Letters { get; set; }
        public int Length { get; set; }
        public int TimesGeussed { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
