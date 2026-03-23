namespace HumanDecoder.Exceptions
{
    public class InvalidPeselLengthException : Exception
    {
        public int Length { get; private set; }

        public InvalidPeselLengthException(int length) : base($"Pesel ma nieprawidłową długość, powinien mieć 11 znaków, a obecnie ma {length} znaków.")
        {
            Length = length;
        }
    }
}
