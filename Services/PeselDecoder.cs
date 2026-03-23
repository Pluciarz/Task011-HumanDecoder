using HumanDecoder.Data;
using HumanDecoder.Exceptions;
using HumanDecoder.Models;

namespace HumanDecoder.Services
{
    public class PeselDecoder
    {
        private readonly Random _random = new();

        public Human Decode(string pesel)
        {
            if (pesel.Length != 11)
                throw new InvalidPeselLengthException(pesel.Length);

            if (!pesel.All(char.IsDigit))
                throw new InvalidPeselFormatException();

            int year = int.Parse(pesel.Substring(0, 2));
            int month = int.Parse(pesel.Substring(2, 2));
            int day = int.Parse(pesel.Substring(4, 2));

            int century;
            if (month >= 81 && month <= 92)
            {
                century = 1800;
                month -= 80;
            }
            else if (month >= 1 && month <= 12)
            {
                century = 1900;
            }
            else if (month >= 21 && month <= 32)
            {
                century = 2000;
                month -= 20;
            }
            else if (month >= 41 && month <= 52)
            {
                century = 2100;
                month -= 40;
            }
            else if (month >= 61 && month <= 72)
            {
                century = 2200;
                month -= 60;
            }
            else
            {
                throw new InvalidPeselMonthException(int.Parse(pesel.Substring(2, 2)));
            }

            year += century;

            DateTime birthDate;
            try
            {
                birthDate = new DateTime(year, month, day);
            }
            catch (ArgumentOutOfRangeException)
            {
                throw new InvalidPeselBirthDateException(day, month, year);
            }

            int genderDigit = pesel[9] - '0';
            Gender gender = (genderDigit % 2 == 0) ? Gender.Woman : Gender.Man;

            bool isValid = ValidateChecksum(pesel);

            return new Human
            {
                BirthDate = birthDate,
                Gender = gender,
                IsValid = isValid
            };
        }

        public string EncodePesel(DateTime birthDate, Gender gender)
        {
            string pesel = EncodeBirthDate(birthDate) + EncodePpp(gender);

            int[] weights = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
            int sum = 0;
            for (int i = 0; i < 10; i++)
            {
                int digit = pesel[i] - '0';
                sum += (digit * weights[i]) % 10;
            }
            int checkDigit = (10 - (sum % 10)) % 10;

            pesel += checkDigit.ToString();
            return pesel;
        }

        private bool ValidateChecksum(string pesel)
        {
            int[] weights = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
            int sum = 0;
            for (int i = 0; i < 10; i++)
            {
                int digit = pesel[i] - '0';
                sum += (digit * weights[i]) % 10;
            }
            int checkDigit = (10 - (sum % 10)) % 10;
            return checkDigit == (pesel[10] - '0');
        }

        private string EncodeBirthDate(DateTime birthDate)
        {
            int year = birthDate.Year;
            int month = birthDate.Month;
            int day = birthDate.Day;

            string yy = (year % 100).ToString("D2");

            if (year >= 1800 && year <= 1899)
                month += 80;
            else if (year >= 2000 && year <= 2099)
                month += 20;
            else if (year >= 2100 && year <= 2199)
                month += 40;
            else if (year >= 2200 && year <= 2299)
                month += 60;

            return $"{yy}{month:D2}{day:D2}";
        }

        private string EncodePpp(Gender gender)
        {
            var serial = _random.Next(0, 100);
            var genderDigit = _random.Next(0, 5) * 2 + (int)gender;

            return $"{serial:D3}{genderDigit}";
        }
    }
}
