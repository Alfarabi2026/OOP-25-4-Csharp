using System.Security.Cryptography;
using System.Text.Encodings.Web;
using WitcherWorld.Application.DTOs;
using WitcherWorld.Application.Interfaces.Repositories;
using WitcherWorld.Application.Interfaces.Services;
using WitcherWorld.Application.Validators;
using WitcherWorld.Domain.Entities;

namespace WitcherWorld.Application.Services;

public class PasswordResetService : IPasswordResetService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IEmailSender _emailSender;

    public PasswordResetService(
        IUserRepository userRepository,
        IPasswordResetTokenRepository tokenRepository,
        IEmailSender emailSender)
    {
        _userRepository = userRepository;
        _tokenRepository = tokenRepository;
        _emailSender = emailSender;
    }

    public async Task<(bool Success, string Message)> ForgotPasswordAsync(
        ForgotPasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
            return (false, "Введите Email.");

        var user = await _userRepository.GetByEmailAsync(
            dto.Email.Trim().ToLowerInvariant());

        const string successMessage =
            "Если аккаунт с таким Email существует, инструкция по сбросу пароля отправлена.";

        if (user == null)
            return (true, successMessage);

        var token = Convert.ToHexString(
            RandomNumberGenerator.GetBytes(32));

        var resetToken = new PasswordResetToken
        {
            UserId = user.Id,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30),
            IsUsed = false
        };

        await _tokenRepository.AddAsync(resetToken);

        var resetLink =
            $"{dto.BaseUrl}/PasswordReset/ResetPassword?token={Uri.EscapeDataString(token)}";

        var safeLink = HtmlEncoder.Default.Encode(resetLink);

        var emailBody = $"""
            <div style="font-family: Arial; background: #171717; color: white; padding: 25px;">
                <h2 style="color: #d4af37;">⚔ WitcherWorld</h2>
                <p>Здравствуйте!</p>
                <p>Вы запросили восстановление пароля.</p>
                <p>Нажмите на кнопку ниже, чтобы создать новый пароль:</p>
                <a href="{safeLink}"
                   style="display: inline-block; padding: 12px 24px;
                          background: #d4af37; color: black;
                          text-decoration: none; border-radius: 5px;">
                    Восстановить пароль
                </a>
                <p>Ссылка действует 30 минут и может быть использована только один раз.</p>
                <p>Если вы не запрашивали восстановление, просто проигнорируйте это письмо.</p>
            </div>
            """;

        await _emailSender.SendEmailAsync(
            user.Email,
            "Восстановление пароля — WitcherWorld",
            emailBody);

        return (true, successMessage);
    }

    public async Task<(bool Success, string Message)> ResetPasswordAsync(
        ResetPasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Token))
            return (false, "Токен отсутствует.");

        if (string.IsNullOrWhiteSpace(dto.NewPassword))
            return (false, "Введите новый пароль.");

        if (dto.NewPassword != dto.ConfirmPassword)
            return (false, "Пароли не совпадают.");

        var validator = new UserValidator();

        var validation = validator.ValidateRegistration(
            new RegisterUserDto
            {
                Username = "ResetUser",
                Email = "reset@example.com",
                Password = dto.NewPassword,
                ConfirmPassword = dto.ConfirmPassword
            });

        if (!validation.IsValid)
            return (false, validation.ErrorMessage);

        var resetToken = await _tokenRepository.GetByTokenAsync(dto.Token);

        if (resetToken == null || resetToken.IsUsed ||
            resetToken.ExpiresAt <= DateTime.UtcNow)
            return (false, "Ссылка недействительна или срок её действия истёк.");

        var user = resetToken.User;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        _userRepository.Update(user);

        resetToken.IsUsed = true;
        await _tokenRepository.UpdateAsync(resetToken);

        return (true, "Пароль успешно изменён. Теперь войдите с новым паролем.");
    }
}