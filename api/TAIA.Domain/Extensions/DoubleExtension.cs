using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace TAIA.Domain.Extensions
{
    public static class DoubleExtension
    {
        public static string ToLocalNumber(this double value, string localeName){
            return value.ToString("N2", CultureInfo.GetCultureInfo(localeName));
        }
    }
}