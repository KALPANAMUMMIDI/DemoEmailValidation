namespace DemoEmailValidation
{
    public static class EmailValidator
    {
        public static bool IsValid(string email)
        {
            return !string.IsNullOrEmpty(email) && email.Contains("@");
        }
    }
}
