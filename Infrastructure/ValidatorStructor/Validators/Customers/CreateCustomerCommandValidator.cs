using FluentValidation;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.ValidatorStructor.Validators.Customers
{
    public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad boş olamaz.")
                .MaximumLength(50);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad boş olamaz.")
                .MaximumLength(50);

            RuleFor(x => x.IdentityNumber)
                .NotEmpty().WithMessage("TC kimlik numarası boş olamaz.")
                .Length(11).WithMessage("TC kimlik numarası 11 haneli olmalıdır.")
                .Matches("^[0-9]{11}$").WithMessage("TC kimlik numarası sadece rakamlardan oluşmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress().WithMessage("Geçersiz email adresi.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarası boş olamaz.")
                .Matches("^[0-9]{10,11}$").WithMessage("Telefon numarası 10–11 haneli olmalıdır.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Adres bilgisi boş olamaz.");
        }
    }
}
