using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserProfileApp.Data;
using UserProfileApp.Models;
using UserProfileApp.Utilities;

namespace UserProfileApp.Controllers;

public class UserProfilesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public UserProfilesController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.UserProfiles
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return View(users);
    }

    public IActionResult Create()
    {
        return View(new UserProfileFormModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserProfileFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (await EmailExistsAsync(model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
            return View(model);
        }

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Parola gerekli.");
            return View(model);
        }

        if (model.Password.Length < 6)
        {
            ModelState.AddModelError(nameof(model.Password), "Parola en az 6 karakter olmalı.");
            return View(model);
        }

        var user = new UserProfile
        {
            FullName = model.FullName,
            Email = model.Email,
            PasswordHash = PasswordHelper.HashPassword(model.Password)
        };

        user.ProfileImagePath = await SaveProfileImageAsync(model.ProfileImage, null);

        _context.Add(user);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Kullanıcı başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await _context.UserProfiles.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var model = new UserProfileFormModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            ExistingProfileImagePath = user.ProfileImagePath
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserProfileFormModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            model.ExistingProfileImagePath ??= (await _context.UserProfiles.AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => x.ProfileImagePath)
                .FirstOrDefaultAsync());
            return View(model);
        }

        var user = await _context.UserProfiles.FirstOrDefaultAsync(x => x.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        if (!string.Equals(user.Email, model.Email, StringComparison.OrdinalIgnoreCase) &&
            await EmailExistsAsync(model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
            model.ExistingProfileImagePath = user.ProfileImagePath;
            return View(model);
        }

        user.FullName = model.FullName;
        user.Email = model.Email;

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            if (model.Password.Length < 6)
            {
                ModelState.AddModelError(nameof(model.Password), "Parola en az 6 karakter olmalı.");
                model.ExistingProfileImagePath = user.ProfileImagePath;
                return View(model);
            }

            user.PasswordHash = PasswordHelper.HashPassword(model.Password);
        }

        user.ProfileImagePath = await SaveProfileImageAsync(model.ProfileImage, user.ProfileImagePath);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Kullanıcı bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await _context.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var user = await _context.UserProfiles.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        DeleteProfileImage(user.ProfileImagePath);
        _context.UserProfiles.Remove(user);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Kullanıcı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.UserProfiles.AnyAsync(u => u.Email == email);
    }

    private async Task<string?> SaveProfileImageAsync(IFormFile? file, string? existingPath)
    {
        if (file == null || file.Length == 0)
        {
            return existingPath;
        }

        var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads");
        if (!Directory.Exists(uploadsRoot))
        {
            Directory.CreateDirectory(uploadsRoot);
        }

        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsRoot, fileName);

        await using var stream = System.IO.File.Create(filePath);
        await file.CopyToAsync(stream);

        DeleteProfileImage(existingPath);

        return $"/uploads/{fileName}";
    }

    private void DeleteProfileImage(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        var sanitizedPath = relativePath.TrimStart('/');
        var physicalPath = Path.Combine(_environment.WebRootPath, sanitizedPath);

        if (System.IO.File.Exists(physicalPath))
        {
            System.IO.File.Delete(physicalPath);
        }
    }
}

