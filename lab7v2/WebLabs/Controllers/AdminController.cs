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
        var list = await users.Users.OrderBy(u => u.Email).ToListAsync();
        var rows = new List<AdminUserRow>();

        foreach (var user in list)
        {
            rows.Add(new AdminUserRow
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName ?? "Unknown",
                IsAdmin = await users.IsInRoleAsync(user, "Admin"),
                Locked = await users.IsLockedOutAsync(user)
            });
        }

        ViewBag.Users = rows;
        ViewBag.TotalUsers = rows.Count;
        ViewBag.AdminCount = rows.Count(x => x.IsAdmin);
        ViewBag.RoleNames = string.Join(", ", await roles.Roles.Select(r => r.Name).ToListAsync());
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
            TempData["Success"] = "Нельзя менять собственную роль.";
            return RedirectToAction(nameof(Index));
        }

        IdentityResult result = await users.IsInRoleAsync(user, "Admin")
            ? await users.RemoveFromRoleAsync(user, "Admin")
            : await users.AddToRoleAsync(user, "Admin");

        if (!result.Succeeded)
            TempData["Success"] = string.Join("; ", result.Errors.Select(e => e.Description));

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
            TempData["Success"] = "Нельзя блокировать собственный аккаунт.";
            return RedirectToAction(nameof(Index));
        }

        if (await users.IsLockedOutAsync(user))
            await users.SetLockoutEndDateAsync(user, null);
        else
        {
            await users.SetLockoutEnabledAsync(user, true);
            await users.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(10));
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