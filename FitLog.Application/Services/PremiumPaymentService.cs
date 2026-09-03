using FitLog.Application.DTOs.Payment;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;
using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;


namespace FitLog.Application.Services;

public class PremiumPaymentService : IPremiumPaymentService
{
    private const decimal PremiumPriceTry = 49.90m;
    private const int PremiumDurationDays = 30;

    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public PremiumPaymentService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public async Task<PremiumPaymentResultDto> ProcessPaymentAsync(string userId, InitiatePremiumPaymentDto dto, string clientIp)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        if (!IsValidCardNumber(dto.CardNumber))
        {
            return new PremiumPaymentResultDto { Success = false, Message = "Geçersiz kart numarası." };
        }

        var settings = _configuration.GetSection("IyzicoSettings");
        var options = new Iyzipay.Options
        {
            ApiKey = settings["ApiKey"],
            SecretKey = settings["SecretKey"],
            BaseUrl = settings["BaseUrl"] ?? "https://sandbox-api.iyzipay.com"
        };

        var priceStr = PremiumPriceTry.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        var request = new CreatePaymentRequest
        {
            Locale = Locale.TR.ToString(),
            ConversationId = Guid.NewGuid().ToString(),
            Price = priceStr,
            PaidPrice = priceStr,
            Currency = Currency.TRY.ToString(),
            Installment = 1,
            BasketId = "PRM" + DateTime.UtcNow.Ticks,
            PaymentChannel = PaymentChannel.WEB.ToString(),
            PaymentGroup = PaymentGroup.PRODUCT.ToString(),
            PaymentCard = new PaymentCard
            {
                CardHolderName = dto.CardHolderName,
                CardNumber = dto.CardNumber.Replace(" ", ""),
                ExpireMonth = dto.ExpireMonth,
                ExpireYear = dto.ExpireYear,
                Cvc = dto.Cvc,
                RegisterCard = 0
            },
            Buyer = new Buyer
            {
                Id = user.Id,
                Name = user.Username,
                Surname = "Kullanıcı",
                GsmNumber = "+905350000000",
                Email = user.Email,
                IdentityNumber = "74300864791", // Iyzico sandbox test değeri
                RegistrationAddress = "Sandbox Test Adresi",
                Ip = string.IsNullOrEmpty(clientIp) ? "85.34.78.112" : clientIp,
                City = string.IsNullOrEmpty(user.City) ? "Istanbul" : user.City,
                Country = "Turkey",
                ZipCode = "34000"
            },
            ShippingAddress = new Address
            {
                ContactName = user.Username,
                City = string.IsNullOrEmpty(user.City) ? "Istanbul" : user.City,
                Country = "Turkey",
                Description = "Sandbox Test Adresi",
                ZipCode = "34000"
            },
            BillingAddress = new Address
            {
                ContactName = user.Username,
                City = string.IsNullOrEmpty(user.City) ? "Istanbul" : user.City,
                Country = "Turkey",
                Description = "Sandbox Test Adresi",
                ZipCode = "34000"
            },
            BasketItems = new List<BasketItem>
{
new BasketItem
{
Id = "fitlog-pro-30",
Name = "FitLog Pro - 30 Gün",
Category1 = "Abonelik",
ItemType = BasketItemType.VIRTUAL.ToString(),
Price = priceStr
}
}
        };

        Payment payment;
        try
        {
            payment = await Task.Run(() => Payment.Create(request, options));
        }
        catch (Exception ex)
        {
            var failedRecord = new PremiumPayment
            {
                UserId = userId,
                Amount = PremiumPriceTry,
                Status = "failed",
                FailReason = ex.Message
            };
            await _unitOfWork.PremiumPayments.AddAsync(failedRecord);
            await _unitOfWork.SaveChangesAsync();
            return new PremiumPaymentResultDto { Success = false, Message = "Ödeme sağlayıcısına ulaşılamadı." };
        }

        if (payment.Status != "success")
        {
            var failMessage = payment.ErrorMessage ?? "Ödeme başarısız oldu.";
            var failedRecord = new PremiumPayment
            {
                UserId = userId,
                IyzicoPaymentId = payment.PaymentId,
                Amount = PremiumPriceTry,
                Status = "failed",
                FailReason = failMessage
            };
            await _unitOfWork.PremiumPayments.AddAsync(failedRecord);
            await _unitOfWork.SaveChangesAsync();
            return new PremiumPaymentResultDto { Success = false, Message = failMessage };
        }

        user.IsPremium = true;
        user.PremiumSince ??= DateTime.UtcNow;
        user.PremiumExpiresAt = DateTime.UtcNow.AddDays(PremiumDurationDays);
        _unitOfWork.Users.Update(user);

        var successRecord = new PremiumPayment
        {
            UserId = userId,
            IyzicoPaymentId = payment.PaymentId,
            Amount = PremiumPriceTry,
            Status = "success"
        };
        await _unitOfWork.PremiumPayments.AddAsync(successRecord);
        await _unitOfWork.SaveChangesAsync();

        return new PremiumPaymentResultDto
        {
            Success = true,
            Message = "Ödeme başarılı! FitLog Pro etkinleştirildi.",
            PremiumExpiresAt = user.PremiumExpiresAt
        };
    }

    private static bool IsValidCardNumber(string cardNumber)
    {
        var digits = cardNumber.Replace(" ", "");
        if (digits.Length < 13 || digits.Length > 19 || !digits.All(char.IsDigit))
            return false;

        int sum = 0;
        bool alternate = false;
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            int n = digits[i] - '0';
            if (alternate)
            {
                n *= 2;
                if (n > 9) n -= 9;
            }
            sum += n;
            alternate = !alternate;
        }
        return sum % 10 == 0;
    }
}










