using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Entities;

namespace WebLabs.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin")]
public class AdminController(
    UserManager<ApplicationUser> users,
    RoleManager<IdentityRole> roles) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var allUsers = await users.Users.OrderBy(u => u.Email).ToListAsync();
        var result = new List<AdminUserRow>();

        foreach (var user in allUsers)
        {
            result.Add(new AdminUserRow
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName ?? "Unknown",
                IsAdmin = await users.IsInRoleAsync(user, "Admin"),
                Locked = await users.IsLockedOutAsync(user)
            });
        }

        ViewBag.Users = result;
        ViewBag.TotalUsers = result.Count;
        ViewBag.AdminCount = result.Count(x => x.IsAdmin);
        ViewBag.Roles = await roles.Roles.Select(r => r.Name).ToListAsync();

        return View();
    }

    [HttpPost("toggle-admin/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAdmin(string id)
    {
        var user = await users.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (user.Id == users.GetUserId(User))
        {
            TempData["AdminError"] = "Нельзя менять собственную роль.";
            return RedirectToAction(nameof(Index));
        }

        if (await users.IsInRoleAsync(user, "Admin"))
            await users.RemoveFromRoleAsync(user, "Admin");
        else
            await users.AddToRoleAsync(user, "Admin");

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("toggle-lock/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id)
    {
        var user = await users.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (user.Id == users.GetUserId(User))
        {
            TempData["AdminError"] = "Нельзя блокировать собственный аккаунт.";
            return RedirectToAction(nameof(Index));
        }

        if (await users.IsLockedOutAsync(user))
            await users.SetLockoutEndDateAsync(user, null);
        else
        {
            await users.SetLockoutEnabledAsync(user, true);
            await users.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        }

        return RedirectToAction(nameof(Index));
    }
}

public class AdminUserRow
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsAdmin { get; set; }
    public bool Locked { get; set; }
}
