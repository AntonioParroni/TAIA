using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace TAIA.Domain.Extensions
{
    public static class DateTimeExtension
    {
        public static string ToLocalDate(this DateTime dateTime, string localeName){
            return dateTime.ToString("d", CultureInfo.GetCultureInfo(localeName));
        }
    }
}