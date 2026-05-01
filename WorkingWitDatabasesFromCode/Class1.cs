using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkingWitDatabasesFromCode
{
    internal class Models
    {
        public class NPC
        {
            [Key]  
            public string name { get; set; }

            public int birthdayDay { get; set; }

            public string birthdaySeason { get; set; }

            public bool isMarriageCandidate { get; set; }
        }
        public class Farmer
        {
            [Key]
            public Guid farmerId { get; set; }

            [MaxLength(50)]
            public string name { get; set; }

            [MaxLength(10)]
            public string gender { get; set; }

            [MaxLength(50)]
            public string favoritAnimal { get; set; }

            [MaxLength(50)]
            public string farmType { get; set; }

            public int gold { get; set; }
        }
    }
}
