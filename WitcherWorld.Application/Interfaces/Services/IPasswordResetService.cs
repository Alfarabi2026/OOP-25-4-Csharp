using WitcherWorld.Application.DTOs;

namespace WitcherWorld.Application.Interfaces.Services;

public interface IPasswordResetService
{
    Task<(bool Success, string Message)> ForgotPasswordAsync(
        ForgotPasswordDto dto);

    Task<(bool Success, string Message)> ResetPasswordAsync(
        ResetPasswordDto dto);
}