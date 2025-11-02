using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;

namespace Shop.Utilities
{
    public static class DateConvertor
    {
        public static string ToShamsi(this DateTime date)
        {
            var pc = new PersianCalendar();
            var year = pc.GetYear(date).ToString();
            var month = pc.GetMonth(date).ToString("00");
            var day = pc.GetDayOfMonth(date).ToString("00");
            var hour = pc.GetHour(date).ToString("00");
            var minute = pc.GetMinute(date).ToString("00");
            var second = pc.GetSecond(date).ToString("00");
            return $"{year}/{month}/{day}-{hour}:{minute}:{second}";
        }
    }
}