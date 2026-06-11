namespace viva_Bakes.Services
{
    public static class PhoneNormalizer
    {
        public static string Normalize(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return string.Empty;
            }

            return new string(phone.Where(char.IsDigit).ToArray());
        }

        public static bool Matches(string? phoneA, string? phoneB)
        {
            var a = Normalize(phoneA);
            var b = Normalize(phoneB);
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
            {
                return false;
            }

            if (a == b)
            {
                return true;
            }

            // Allow match when one ends with the other (e.g. +91 prefix)
            return a.EndsWith(b, StringComparison.Ordinal) || b.EndsWith(a, StringComparison.Ordinal);
        }
    }
}
