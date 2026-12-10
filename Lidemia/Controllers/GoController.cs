// Created on 10/12/2026 14:20 by Laserson

using Microsoft.AspNetCore.Mvc;

namespace Lidemia.Controllers;

[Route("[controller]")]
public class GoController : Controller
{
    [HttpGet("[action]")]
    public IActionResult Support()
    {
        return View();
    }

    [HttpGet("[action]")]
    public IActionResult PrivacyPolicy()
    {
        return View();
    }

    [HttpGet("[action]")]
    public IActionResult TermsOfUse()
    {
        return View();
    }

    [HttpGet("TermsOfUse/Supplier")]
    public IActionResult SupplierTermsOfUse()
    {
        return View();
    }

    [HttpGet("TermsOfUse/Customer")]
    public IActionResult CustomerTermsOfView()
    {
        return View();
    }
}