namespace HumanDecoder.Exceptions
{
    public class InvalidPeselFormatException : Exception
    {
        public InvalidPeselFormatException() : base("PESEL powinien składać się wyłącznie z cyfr.")
        {
        }
    }
}
