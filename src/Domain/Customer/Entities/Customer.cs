using Domain.Common;
using Domain.Common.Results;
using Domain.Customer.CustomerErrors ;
using Domain.Customer.Events;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace Domain.Customer.Entities
{
    public class Customer:AuditableEntity
    {
        public string Name { set; get; } = string.Empty; 
        public string PhoneNumber{ set; get; } = string.Empty; 
        public string Email{ set; get; } = string.Empty; 
        public string Address{ set; get; } = string.Empty;
        public List<Vheicle.Entities.Vheicle> Vheicles { set; get; } = [];

        private Customer() { }

        private Customer(Guid Id ,string name, string phoneNumber, string email, string address)
            :base(Id)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
        }
        public static Result<Customer> Create(Guid Id,string name, string phoneNumber, string email, string address) 
        {
            if (string.IsNullOrWhiteSpace(name))
                return Errors.NameRequired;
             
            if(string.IsNullOrWhiteSpace(address))
                return Errors.AddressRequired;

            if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, "^[^0-9()\\-]+$"))
                return Errors.PhoneNumberRequired;

            if (string.IsNullOrWhiteSpace(email) || Regex.IsMatch(email, "^[A-Za-z0-9._%+-]+@(?:gmail|email)\\.com$"))
                return Errors.EmailRequired;

            var NewCustomer = new Customer(Id, name, phoneNumber, email, address);

            NewCustomer.AddDomainEvent(new CreatedCustomer());

            return NewCustomer;
        }
        public  Result<Updated> Update(string name, string phoneNumber, string email, string address)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Errors.NameRequired;

            if (string.IsNullOrWhiteSpace(address))
                return Errors.AddressRequired;

            if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, "^[^0-9()\\-]+$"))
                return Errors.PhoneNumberRequired;

            if (string.IsNullOrWhiteSpace(email) || Regex.IsMatch(phoneNumber, "^[A-Za-z0-9._%+-]+@(?:gmail|email)\\.com$"))
                return Errors.EmailRequired ;

            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;

            AddDomainEvent(new UpdatedCustomer());

            return Result.Updated;
        }
    
    }
}
