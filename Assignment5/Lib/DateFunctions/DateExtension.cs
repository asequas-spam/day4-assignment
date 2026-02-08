namespace Lib.DateFunctions
{
    public static class DateExtensions
    {
        public static bool IsWeekend(this DateTime dt)
            => dt.DayOfWeek == DayOfWeek.Saturday || dt.DayOfWeek == DayOfWeek.Sunday;

        public static int DaysBetween(this DateTime d1, DateTime d2)
            => Math.Abs((d2.Date - d1.Date).Days);

        public static int AgeInYears(this DateTime dob)
        {
            var today = DateTime.Today;
            int age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
