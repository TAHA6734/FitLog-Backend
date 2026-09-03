using FitLog.Application.DTOs.Payment;

namespace FitLog.Application.Interfaces;

public interface IPremiumPaymentService
{
    Task<PremiumPaymentResultDto> ProcessPaymentAsync(string userId, InitiatePremiumPaymentDto dto, string clientIp);
}



