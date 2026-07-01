// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using TicketSystem.Data;
using TicketSystem.Data.Data;
using TicketSystem.Models.Identity;
using TicketSystem.Models.ViewModels;
using TicketSystem.Utilities;

namespace TicketSystem.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserStore<ApplicationUser> _userStore;
    private readonly IUserEmailStore<ApplicationUser> _emailStore;
    private readonly ILogger<RegisterModel> _logger;
    private readonly IEmailSender _emailSender;
    //Dbcontext
    private readonly ApplicationDbContext _dbContext;
    //Use RoleManager
    private readonly RoleManager<IdentityRole> _roleManager;
    

    //Departments
    public List<SelectListItem> Departments { get; set; } = new();


   

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        IUserStore<ApplicationUser> userStore,
        SignInManager<ApplicationUser> signInManager,
        ILogger<RegisterModel> logger,
        IEmailSender emailSender,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext dbContext)
    {
        _userManager = userManager;
        _userStore = userStore;
        _emailStore = GetEmailStore();
        _signInManager = signInManager;
        _logger = logger;
        _emailSender = emailSender;
        //Role Manager
        _roleManager = roleManager;
        //dbcontext
        _dbContext = dbContext;




    
    }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    [BindProperty]
    public InputModel Input { get; set; } = default!;

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public string? ReturnUrl { get; set; }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public IList<AuthenticationScheme>? ExternalLogins { get; set; }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public class InputModel
    {
        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = default!;

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = default!;

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }



        //CUSTOM ADDED INPUT VALUES FOR REGISTER IN DATABASE AND VIEW(html view).
        [Required(ErrorMessage = "First Name is Required")]
        public  string? FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is Required")]
        public  string? LastName { get; set; }

        //[Required(ErrorMessage = "Address is Required")]
        public  string? Address { get; set; }

        //[Required(ErrorMessage = "City is Required")]
        public  string? City { get; set; }

        //[Required(ErrorMessage = "Country is Required")]
        public  string? Country { get; set; }

        //[Required(ErrorMessage = "Phone is Required")]
        public  string? PhoneNumber { get; set; }

        //Department ID
        [Required(ErrorMessage = "Department is required")]
        public int? DepartmentId { get; set; } // 👈 NUEVO


        //ROLES 
        public List<RoleVM>? Roles { get; set; }

        //ID
        public string? Id { get; set; }

    }



    // 👇 AQUÍ VA EL MÉTODO
    private async Task LoadDropdowns()
    {
        Departments = await _dbContext.Departments
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.ShortName
            })
            .ToListAsync();
    }



    public async Task OnGetEditAsync(string id)
    {
        // Cargar departamentos (dropdown)
        Departments = await _dbContext.Departments
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            })
            .ToListAsync();

        // Validar ID
        if (string.IsNullOrEmpty(id))
        {
            Input = new InputModel();
            return;
        }

        // Buscar usuario en Identity
        var user = await _userManager.FindByIdAsync(id);
        //GetRoles
        var allRoles = await _roleManager.Roles.ToListAsync();

        var userRoles = await _userManager.GetRolesAsync(user);

        if (user == null)
        {
            Input = new InputModel();
            return;
        }

        // Mapear datos al formulario
        Input = new InputModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            DepartmentId = user.DepartmentId,
            Id = id,

            // Password NO se llena nunca por seguridad

            //ROLES
            Roles = allRoles.Select(r => new RoleVM
            {
                Name = r.Name,
                IsSelected = userRoles.Contains(r.Name)
            }).ToList()
        };

       
    }


    public async Task OnGetAsync(string? id = null, string? returnUrl = null)
    {
        ReturnUrl = returnUrl;

        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        // Departments dropdown
        Departments = await _dbContext.Departments
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            })
            .ToListAsync();

        // 🔥 SIEMPRE inicializar Input
        Input = new InputModel();

        // =========================
        // 🟢 CREATE MODE
        // =========================
        var allRoles = await _roleManager.Roles.ToListAsync();
        if (string.IsNullOrEmpty(id))
        {
            

            Input.Roles = allRoles.Select(r => new RoleVM
            {
                Name = r.Name,
                IsSelected = false
            }).ToList();

            return;

            //Input.Roles = new List<RoleVM>();
            //return;
        }

        // =========================
        // 🔵 EDIT MODE
        // =========================
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return;

        var userRoles = await _userManager.GetRolesAsync(user);

        Input = new InputModel
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            DepartmentId = user.DepartmentId,

            Roles = allRoles.Select(r => new RoleVM
            {
                Name = r.Name,
                IsSelected = userRoles.Contains(r.Name)
            }).ToList()
        };


        /*
        ReturnUrl = returnUrl;
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        //Departments Load dropdown
        Departments = await _dbContext.Departments
            .Select(d=> new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            }).ToListAsync();
        */

    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();


        //Validar Departamento
        if (Input.DepartmentId == null || Input.DepartmentId == 0)
        {
            ModelState.AddModelError("Input.DepartmentId", "Please select a valid department");
            await LoadDropdowns();
            return Page();
        }

        if (!ModelState.IsValid)
        {
            foreach (var error in ModelState)
            {
                foreach (var e in error.Value.Errors)
                {
                    _logger.LogError($"{error.Key} => {e.ErrorMessage}");
                }
            }
        }


        if (ModelState.IsValid)
        {
            var user = CreateUser();
            //Add Entity Variables
            user.FirstName = Input.FirstName;
            user.LastName = Input.LastName;
            user.Address = Input.Address;
            user.City = Input.City;
            user.Country = Input.Country;
            user.PhoneNumber = Input.PhoneNumber;

            await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                /*
                //Manager
                if (!await _roleManager.RoleExistsAsync(CustomRoles.Manager))
                {
                    await _roleManager.CreateAsync(new IdentityRole(CustomRoles.Manager));
                }
                //Admin
                if (!await _roleManager.RoleExistsAsync(CustomRoles.Admin))
                {
                    await _roleManager.CreateAsync(new IdentityRole(CustomRoles.Admin));
                }
                //Supervisor
                if (!await _roleManager.RoleExistsAsync(CustomRoles.Supervisor))
                {
                    await _roleManager.CreateAsync(new IdentityRole(CustomRoles.Supervisor));
                }
                //Support
                if (!await _roleManager.RoleExistsAsync(CustomRoles.Support))
                {
                    await _roleManager.CreateAsync(new IdentityRole(CustomRoles.Support));
                }
                //User
                if (!await _roleManager.RoleExistsAsync(CustomRoles.User))
                {
                    await _roleManager.CreateAsync(new IdentityRole(CustomRoles.User));
                }
                */

                //Obtain role selected.
                string role = Request.Form["radRoleUser"].ToString();

                //validate if role selected is admin
                if (role == CustomRoles.Manager)
                {
                    await _userManager.AddToRoleAsync(user, CustomRoles.Manager);
                }
                else if (role == CustomRoles.Admin)
                {
                    await _userManager.AddToRoleAsync(user, CustomRoles.Admin);

                }
                else if (role == CustomRoles.Supervisor)
                {
                    await _userManager.AddToRoleAsync(user, CustomRoles.Supervisor);

                }
                else if (role == CustomRoles.Support)
                {
                    await _userManager.AddToRoleAsync(user, CustomRoles.Support);

                }
                else
                {
                    await _userManager.AddToRoleAsync(user, CustomRoles.User);
                }





                _logger.LogInformation("User created a new account with password.");

                var userId = await _userManager.GetUserIdAsync(user);
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                    protocol: Request.Scheme)!;

                await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                if (_userManager.Options.SignIn.RequireConfirmedAccount)
                {
                    return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                }
                else
                {
                    Console.WriteLine("EntroAqui1");
                    //SI Quien esta registrando es el Departamento de Information Systems
                    //User that is already logged in
                    var currentUser = await _userManager.GetUserAsync(User);
                    if (currentUser == null)
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                    }


                    // SI todo salió bien
                    TempData["SuccessMessage"] = "User registered successfully";
                    return LocalRedirect(returnUrl);
                }
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        // If we got this far, something failed, redisplay form
        return Page();
    }


    //ON POST ASYNC CON JAVASCRIPT
    public async Task<IActionResult> OnPostAsyncJS()
    {
        if (!ModelState.IsValid)
        {
            return new JsonResult(new
            {
                success = false,
                message = "Validation failed"
            });
        }

        var user = CreateUser();
        //Add Entity Variables
        user.FirstName = Input.FirstName;
        user.LastName = Input.LastName;
        user.Address = Input.Address;
        user.City = Input.City;
        user.Country = Input.Country;
        user.PhoneNumber = Input.PhoneNumber;
        user.DepartmentId = Input.DepartmentId;
        user.EmailConfirmed = true;



        await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
        await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
        var result = await _userManager.CreateAsync(user, Input.Password);

        if (!result.Succeeded)
        {
            return new JsonResult(new
            {
                success = false,
                message = string.Join(", ", result.Errors.Select(e => e.Description))
            });
        }

        // ASIGNAR ROLES AQUÍ
        if (Input.Roles != null)
        {
            var selectedRoles = Input.Roles
                .Where(r => r.IsSelected)
                .Select(r => r.Name)
                .ToList();

            foreach (var role in selectedRoles)
            {
                await _userManager.AddToRoleAsync(user, role);
            }
        }else
        {
            await _userManager.AddToRoleAsync(user, "User");
        }




            return new JsonResult(new
        {
            success = true,
            message = "User Registered Successfully"
        });
    }

    public async Task<IActionResult> OnPostEditAsyncJS()
    {
        ModelState.Remove("Input.Password");
        ModelState.Remove("Input.ConfirmPassword");

        if (!ModelState.IsValid)
        {
            return new JsonResult(new
            {
                success = false,
                message = "Validation failed"
            });
        }

        var user = await _userManager.FindByIdAsync(Input.Id);

        if (user == null)
        {
            return new JsonResult(new
            {
                success = false,
                message = "User not found"
            });
        }


        //Add Entity Variables
        user.FirstName = Input.FirstName;
        user.LastName = Input.LastName;
        //user.Address = Input.Address;
        //user.City = Input.City;
        //user.Country = Input.Country;
        //user.PhoneNumber = Input.PhoneNumber;
        user.DepartmentId = Input.DepartmentId;
        user.EmailConfirmed = true;



        await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
        await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return new JsonResult(new
            {
                success = false,
                message = string.Join(", ", updateResult.Errors.Select(e => e.Description))
            });
        }


        var userRoles = await _userManager.GetRolesAsync(user);

        // remover todos los roles actuales
        await _userManager.RemoveFromRolesAsync(user, userRoles);

        // agregar los nuevos seleccionados
        var selectedRoles = Input.Roles
            .Where(r => r.IsSelected)
            .Select(r => r.Name)
            .ToList();

        foreach (var role in selectedRoles)
        {
            await _userManager.AddToRoleAsync(user, role);
        }




        // 🔑 PASSWORD SOLO SI VIENE LLENA
        if (!string.IsNullOrEmpty(Input.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var passResult = await _userManager.ResetPasswordAsync(user, token, Input.Password);

            if (!passResult.Succeeded)
            {
                return new JsonResult(new
                {
                    success = false,
                    message = string.Join(", ", passResult.Errors.Select(e => e.Description))
                });
            }
        }

        return new JsonResult(new
        {
            success = true,
            message = "User updated successfully"
        });


    }


    private ApplicationUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<ApplicationUser>();
        }
        catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
        }
    }

    private IUserEmailStore<ApplicationUser> GetEmailStore()
    {
        if (!_userManager.SupportsUserEmail)
        {
            throw new NotSupportedException("The default UI requires a user store with email support.");
        }
        return (IUserEmailStore<ApplicationUser>)_userStore;
    }
}
