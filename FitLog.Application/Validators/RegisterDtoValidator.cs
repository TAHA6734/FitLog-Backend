using FluentValidation;
using FitLog.Application.DTOs.Auth;

namespace FitLog.Application.Validators
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator() {

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Kullanıcı adı boş olamaz.")
                .MinimumLength(3).WithMessage("Kullanıcı adı en az 3 karakter olmalı.")
                .MaximumLength(30).WithMessage("Kullanıcı adı en fazla 30 karakter olabilir.");


            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta  boş olamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.");


            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre boş olamaz.")
                .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalı.");
                


        }
    }
}
