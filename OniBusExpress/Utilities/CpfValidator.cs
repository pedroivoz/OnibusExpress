using System.Text.RegularExpressions;

namespace OniBusExpress.Utilities
{
    public class CpfValidator
    {
        public static string Normalize(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return string.Empty;

            return Regex.Replace(cpf, "[^0-9]", "");
        }

        public static bool IsValid(string cpf)
        {
            cpf = Normalize(cpf);

            if (cpf.Length != 11)
                return false;

            if (cpf.Distinct().Count() == 1)
                return false;

            int[] numbers = cpf.Select(c => c - '0').ToArray();

            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                sum += numbers[i] * (10 - i);
            }

            int remainder = sum % 11;
            int firstDigit = remainder < 2 ? 0 : 11 - remainder;

            if (numbers[9] != firstDigit)
                return false;

            sum = 0;
            for (int i = 0; i < 10; i++)
            {
                sum += numbers[i] * (11 - i);
            }

            remainder = sum % 11;
            int secondDigit = remainder < 2 ? 0 : 11 - remainder;

            return numbers[10] == secondDigit;
        }
    }
}