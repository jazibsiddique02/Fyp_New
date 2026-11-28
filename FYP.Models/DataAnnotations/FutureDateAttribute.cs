using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FYP.Models.DataAnnotations
{
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value is DateOnly dateValue)
            {
                return dateValue > DateOnly.FromDateTime(DateTime.Now);
            }
            return false;
        }
    }

}
