// using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Models.ViewModels;
// using StudentApp.Models;

namespace StudentApp.Controllers;

public class TestController : Controller
{
    private static List<UserViewModel> userList = new();
    public IActionResult Index()
    {
        // ViewBag.Name = "Kunakorn";
        // ViewBag.Score = 95;

        var vm = new UserViewModel
        {
            Users = userList
        };
        return View(vm);
    }
    [HttpPost]
    public IActionResult Index(UserViewModel formData)
    {
        userList.Add(new UserViewModel
        {
            Name = formData.Name,
            Email = formData.Email,
            Phone = formData.Phone,
            Password = formData.Password
        });

        return RedirectToAction("Index");
    }
}