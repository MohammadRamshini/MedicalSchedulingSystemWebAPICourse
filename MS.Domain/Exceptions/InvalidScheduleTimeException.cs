namespace MS.Domain.Exceptions
{
    public class InvalidScheduleTimeException : Exception
    {
        public InvalidScheduleTimeException() : base("زمانبندی موردنظر خارج از ساعات کاری است") { }
    }
}
