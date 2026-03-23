namespace HumanDecoder.Exceptions
{
    public class InvalidPeselBirthDateException : Exception
    {
        public int Day { get; private set; }
        public int Month { get; private set; }
        public int Year { get; private set; }

        public InvalidPeselBirthDateException(int day, int month, int year)
            : base($"Nieprawidłowa data urodzenia: {day:D2}.{month:D2}.{year}")
        {
            Day = day;
            Month = month;
            Year = year;
        }
    }
}
