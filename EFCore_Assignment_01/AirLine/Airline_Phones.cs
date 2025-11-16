using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_Assignment_01.Aircraft
{
    public class Airline_Phones
    {
        [Key]

        public int AL_Id { get; set; }
        public string Phones { get; set; }
    }

}
