using Microsoft.AspNetCore.Mvc;
using WitcherWorld.Application.DTOs;
using WitcherWorld.Application.Interfaces.Services;

namespace WitcherWorld.Controllers;

public class PasswordResetController : Controller
{
    private readonly IPasswordResetService _passwordResetService;

    public PasswordResetController(
        IPasswordResetService passwordResetService)
    {
        _passwordResetService = passwordResetService;
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        dto.BaseUrl = $"{Request.Scheme}://{Request.Host}";

        var result = await _passwordResetService.ForgotPasswordAsync(dto);

        ViewBag.Message = result.Message;
        ViewBag.Success = result.Success;

        return View(dto);
    }
    [HttpGet]
    public IActionResult ResetPassword(string token)
    {
        return View(new ResetPasswordDto { Token = token });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        var result = await _passwordResetService.ResetPasswordAsync(dto);

        if (!result.Success)
        {
            ViewBag.Error = result.Message;
            return View(dto);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction("Login", "Account");
    }
}