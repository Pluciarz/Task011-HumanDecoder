using System;
using System.Collections.Generic;
using System.Text;
using HumanDecoder.Data;

namespace HumanDecoder.Models
{
    internal class Human
    {
        public DateTime BirthDate { get; set; }
        public Gender Gender { get; set; }
        public bool IsValid { get; set; }
    }
}
