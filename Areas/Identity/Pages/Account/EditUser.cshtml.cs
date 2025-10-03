using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Hall_Schedule.Areas.Identity.Pages.Account
{
    [Authorize(Roles = "سوبر يوزر")]
    public class EditUserModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public EditUserModel(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [BindProperty]
        public string UserId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "حقل البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
        public string Email { get; set; }

        [BindProperty]
        [StringLength(100, ErrorMessage = "كلمة المرور يجب أن تكون على الأقل {2} وأقصى {1} حرف.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور الجديدة")]
        public string? NewPassword { get; set; } // تغيير إلى nullable

        [BindProperty]
        [DataType(DataType.Password)]
        [Display(Name = "تأكيد كلمة المرور الجديدة")]
        [Compare("NewPassword", ErrorMessage = "كلمة المرور وتأكيدها غير متطابقين.")]
        public string? ConfirmPassword { get; set; } // تغيير إلى nullable

        [BindProperty]
        public List<string> SelectedRoles { get; set; } = new List<string>();

        public List<SelectListItem> AllRoles { get; set; } = new List<SelectListItem>();

        public async Task<IActionResult> OnGetAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            UserId = user.Id;
            Email = user.Email;

            var userRoles = await _userManager.GetRolesAsync(user);
            var allRoles = _roleManager.Roles.ToList();

            AllRoles = allRoles.Select(r => new SelectListItem
            {
                Text = r.Name,
                Value = r.Name,
                Selected = userRoles.Contains(r.Name)
            }).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // التحقق من صحة كلمة المرور فقط إذا تم إدخالها
            if (!string.IsNullOrEmpty(NewPassword))
            {
                if (NewPassword.Length < 6 || NewPassword.Length > 100)
                {
                    ModelState.AddModelError("NewPassword", "كلمة المرور يجب أن تكون بين 6 و 100 حرف.");
                }

                if (NewPassword != ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "كلمة المرور وتأكيدها غير متطابقين.");
                }
            }

            if (!ModelState.IsValid)
            {
                // إعادة تحميل الأدوار إذا فشل التحقق من الصحة
                var allRoles = _roleManager.Roles.ToList();
                AllRoles = allRoles.Select(r => new SelectListItem
                {
                    Text = r.Name,
                    Value = r.Name,
                    Selected = SelectedRoles.Contains(r.Name)
                }).ToList();

                return Page();
            }

            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                return NotFound();
            }

            // تحديث البريد الإلكتروني إذا تغير
            if (user.Email != Email)
            {
                var existingUser = await _userManager.FindByEmailAsync(Email);
                if (existingUser != null && existingUser.Id != user.Id)
                {
                    ModelState.AddModelError(string.Empty, "البريد الإلكتروني مستخدم بالفعل");
                    return Page();
                }

                user.Email = Email;
                user.UserName = Email;
                user.NormalizedEmail = _userManager.NormalizeEmail(Email);
                user.NormalizedUserName = _userManager.NormalizeName(Email);
                user.EmailConfirmed = true;

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    foreach (var error in updateResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return Page();
                }
            }

            // تحديث كلمة المرور فقط إذا تم إدخالها
            if (!string.IsNullOrEmpty(NewPassword))
            {
                // إذا كان للمستخدم كلمة مرور حالية، قم بتغييرها
                if (await _userManager.HasPasswordAsync(user))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var result = await _userManager.ResetPasswordAsync(user, token, NewPassword);
                    if (!result.Succeeded)
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        return Page();
                    }
                }
                else
                {
                    // إذا لم يكن للمستخدم كلمة مرور، أضف كلمة مرور جديدة
                    var result = await _userManager.AddPasswordAsync(user, NewPassword);
                    if (!result.Succeeded)
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        return Page();
                    }
                }
            }

            // تحديث الأدوار
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRolesAsync(user, SelectedRoles);

            TempData["SuccessMessage"] = "تم تحديث بيانات المستخدم بنجاح";
            return RedirectToPage("ManageUsers");
        }
    }
}