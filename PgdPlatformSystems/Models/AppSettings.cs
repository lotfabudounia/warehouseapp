using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Models
{
    public class AppSettings
    {
        public string IsTest { get; set; }
        public string MessageIsTest { get; set; }
        public string MobileTest { get; set; }

        public string UpdateHRVacation { get; set; }
        public string ByUser { get; set; }
    }
    public static partial class StringExtensions
    {
        public static String ConvertNumerals(this string source,
                                             CultureInfo culture = null)
        {
            if (null == source)
                return null;

            if (null == culture)
                culture = CultureInfo.CurrentCulture;

            string[] digits = culture.NumberFormat.NativeDigits.Length >= 10
              ? culture.NumberFormat.NativeDigits
              : CultureInfo.InvariantCulture.NumberFormat.NativeDigits;

            return string.Concat(source
              .Select(c => char.IsDigit(c)
                 ? digits[(int)(char.GetNumericValue(c) + 0.5)]
                 : c.ToString()));
        }
    }
    public class AppHelper
    {


        public static DateTime GetGregorianDateTime(string hijriDateTime, string hijriDateTimeFormat, bool isUmAlQura)
        {
            DateTime DT;
            CultureInfo ArabicCulture = new CultureInfo("ar-SA");
            if (isUmAlQura)
            {
                try
                {
                    ArabicCulture.DateTimeFormat.Calendar = new UmAlQuraCalendar();
                    DT = DateTime.ParseExact(hijriDateTime, hijriDateTimeFormat, ArabicCulture.DateTimeFormat);
                }
                catch (Exception)
                {
                    ArabicCulture.DateTimeFormat.Calendar = new HijriCalendar();
                    DT = DateTime.ParseExact(hijriDateTime, hijriDateTimeFormat, ArabicCulture.DateTimeFormat);
                }
            }
            else
                DT = DateTime.ParseExact(hijriDateTime, hijriDateTimeFormat, ArabicCulture.DateTimeFormat);
            return DT;
        }
        public static DateTime GetHijriDate(string GregorianDate)
        {
            int StartDate_index_m = GregorianDate.IndexOf('/', 6);
            int year = int.Parse(GregorianDate.Substring(0, 4));
            int month = int.Parse(GregorianDate.Substring(5, StartDate_index_m - 5));
            int day = int.Parse(GregorianDate.Substring(StartDate_index_m + 1, 2));
            DateTime NewGregorianDate = new DateTime(year, month, day);

            string Date_str = GetHijriDateTime(NewGregorianDate.ToString("yyyy/MM/dd"), "yyyy/MM/dd", true);
            if (Date_str.Length >= 10)
            {
                int tempStartDate_index_m = Date_str.IndexOf('/', 6);
                int tempYear = int.Parse(Date_str.Substring(0, 4));
                int tempMonth = int.Parse(Date_str.Substring(5, StartDate_index_m - 5));
                int tempDay = int.Parse(Date_str.Substring(StartDate_index_m + 1, 2));
                if (tempMonth == 2 && tempDay >= 29)
                {
                    Date_str = tempYear.ToString() + "/03" + "/01";
                }

                if (Date_str.Length >= 10)
                {
                    NewGregorianDate = new DateTime(int.Parse(Date_str.Substring(0, 4)), int.Parse(Date_str.Substring(5, 2)), int.Parse(Date_str.Substring(8, 2)));
                }
            }

            return NewGregorianDate;
        }
        public static string GetHijriDateTime(string gregorianStringDateTime, string dateTimeFormat, bool useUmAlQura)
        {
            string date = "";
            CultureInfo arabicCulture = new CultureInfo("ar-SA");
            CultureInfo englishCulture = new CultureInfo("en-us");
            DateTime gregorianDateTime = DateTime.ParseExact(gregorianStringDateTime, dateTimeFormat, null);
            if (useUmAlQura)
            {
                try
                {
                    arabicCulture.DateTimeFormat.Calendar = new UmAlQuraCalendar();
                    date = gregorianDateTime.ToString(dateTimeFormat, arabicCulture.DateTimeFormat);
                }
                catch (Exception)
                {
                    arabicCulture.DateTimeFormat.Calendar = new HijriCalendar();
                    date = gregorianDateTime.ToString(dateTimeFormat, arabicCulture.DateTimeFormat);
                }
            }
            else
                date = gregorianDateTime.ToString(dateTimeFormat, arabicCulture.DateTimeFormat);
            return date;
        }
        public static string GetGregorianDateString(string HijriDate)
        {
            string Date_str = "";
            //int StartDate_index_m = HijriDate.IndexOf('/', 6);
            //int year = int.Parse(HijriDate.Substring(0, 4));
            //int month = int.Parse(HijriDate.Substring(5, StartDate_index_m - 5));
            //int day = int.Parse(HijriDate.Substring(StartDate_index_m + 1, 2));
            //string sDay = (day.ToString().Length == 1) ? "0" + day.ToString() : day.ToString();
            //string sMonth = (month.ToString().Length == 1) ? "0" + month.ToString() : month.ToString();

            //DateTime NewHijriDate = new DateTime(year, month, day);
            //string hdate =  year + "/" + sMonth + "/" + sDay;
            DateTime GregorianDate = GetGregorianDateTime(HijriDate, "yyyy/MM/dd", true);
            //DateTime GregorianDate = DatetTimeUtils.GetGregorianDateTime(NewHijriDate.ToString("yyyy/MM/dd"), CommonFunction.DefaultFormat, false);
            Date_str = GregorianDate.ToString("yyyy/MM/dd");

            return Date_str;
        }
        public static string ConvertDateCalendar(DateTime DateConv, string Calendar, string DateLangCulture)
        {
            System.Globalization.DateTimeFormatInfo DTFormat;
            DateLangCulture = DateLangCulture.ToLower();
            /// We can't have the hijri date writen in English. We will get a runtime error - LAITH - 11/13/2005 1:01:45 PM -

            if (Calendar == "Hijri" && DateLangCulture.StartsWith("en-"))
            {
                DateLangCulture = "ar-sa";
            }

            /// Set the date time format to the given culture - LAITH - 11/13/2005 1:04:22 PM -
            DTFormat = new System.Globalization.CultureInfo(DateLangCulture, false).DateTimeFormat;

            /// Set the calendar property of the date time format to the given calendar - LAITH - 11/13/2005 1:04:52 PM -
            switch (Calendar)
            {
                case "Hijri":
                    DTFormat.Calendar = new System.Globalization.HijriCalendar();
                    break;

                case "Gregorian":
                    DTFormat.Calendar = new System.Globalization.GregorianCalendar();
                    break;

                default:
                    return "";
            }

            /// We format the date structure to whatever we want - LAITH - 11/13/2005 1:05:39 PM -
            DTFormat.ShortDatePattern = "dd/MM/yyyy";
            return (DateConv.Date.ToString("f", DTFormat));
        }
    }
}
