using Domain.Common.Results
;
namespace Domain.Customer.CustomerErrors
{
    public static class Errors
    {
        public static Error NameRequired => 
            new Error(nameof(NameRequired), "Name Can not be empty or white spaces", ErrorType.Validation);
    
        public static Error AddressRequired => 
            new Error(nameof(NameRequired), "Address Can not be empty or white spaces", ErrorType.Validation);
    
        public static Error EmailRequired => 
            new Error(nameof(NameRequired), "Invalid Email , Email should End with @gmail.com or @email.com", ErrorType.Validation);
    
        public static Error PhoneNumberRequired => 
            new Error(nameof(NameRequired), "Invalid PhoneNumber ", ErrorType.Validation);
    
    }
}
