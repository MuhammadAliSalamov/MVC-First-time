using System;
using Microsoft.AspNetCore.Mvc;
namespace MVCIntro.Controllers;

public class AuthController
{
    public string Login()
    {
        return "Login sehvesi";
    }
    public string Register()
    {
        return  "Register sehvesi";
    }
}

