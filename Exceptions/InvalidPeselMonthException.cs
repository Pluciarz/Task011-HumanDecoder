namespace HumanDecoder.Exceptions
{
    public class InvalidPeselMonthException : Exception
    {
        public int Month { get; private set; }

        public InvalidPeselMonthException(int month) : base($"Nieprawidłowy miesiąc w numerze PESEL: {month}.")
        {
            Month = month;
        }
    }
}
