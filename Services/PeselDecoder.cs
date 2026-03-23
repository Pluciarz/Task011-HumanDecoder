using HumanDecoder.Data;
using Microsoft.Maui.Graphics.Text;
using System;
using System.Collections.Generic;
using System.Text;

namespace HumanDecoder.Services
{
    internal class PeselDecoder
    {
        private Random _random = new();
        public string EncodePesel(DateTime birthDate, Gender gender)
        {
            int suma = 0;
            int i = 0;
            int[] weights = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
            string pesel = EncodeBirthDate(birthDate) + EncodePpp(gender);
            foreach (int weight in weights)
            {
                if (pesel[i] * weight > 9)
                {
                    suma += pesel[i] % 10 * weight;
                }
                else
                {
                    suma += pesel[i] % 10 * weight;
                }
                i++;
            }
            if (suma > 9)
            {
                suma = 10 - suma % 10;
            }
            else
            {
                suma = 10 - suma;
            }
            pesel += suma.ToString();
            return pesel;
        }

        private string EncodeBirthDate(DateTime birthDate)
        {
            string year = birthDate.ToString("yyyy");
            string month = birthDate.ToString("MM");
            string day = birthDate.ToString("dd");
            int monthInt = Int32.Parse(month);
            int yearInt = Int32.Parse(year);
            if (yearInt >= 1800 && yearInt <= 1899)
            {
                monthInt += 80;
                month = monthInt.ToString();
            }
            else if (yearInt >= 2000 && yearInt <= 2099)
            {
                monthInt += 20;
                month = monthInt.ToString();
            }
            else if (yearInt >= 2100 && yearInt <= 2199)
            {
                monthInt += 40;
                month = monthInt.ToString();
            }
            else if (yearInt >= 2200 && yearInt <= 2299)
            {
                monthInt += 60;
                month = monthInt.ToString();
            }
            return year + month + day;
        }

        private string EncodePpp(Gender gender)
        {
            var serial = _random.Next(0, 1000);
            var genderDigit = _random.Next(0, 5) * 2 + (int)gender;

            return $"{serial:D3}{genderDigit}";
        }
    }
}
