using PhoneNumbers;

namespace ECommerce.Utils
{
        public static class PhoneNumberValidator
        {
            public static bool IsValidPhoneNumber(string phoneNumber, string regionCode = "PK") // default is US
            {
                if (string.IsNullOrWhiteSpace(phoneNumber))
                    return false;

                try
                {
                    var phoneUtil = PhoneNumberUtil.GetInstance();
                    var parsedNumber = phoneUtil.Parse(phoneNumber, regionCode);

                    return phoneUtil.IsValidNumber(parsedNumber);
                }
                catch
                {
                    return false;
                }
            }
        }
    
}
