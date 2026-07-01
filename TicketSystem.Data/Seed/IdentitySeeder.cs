using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Transactions;
using TicketSystem.Data.Data;
using TicketSystem.Models.Identity;
using TicketSystem.Models.Models;

namespace TicketSystem.Data.Seed
{
    public class IdentitySeeder
    {

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            //base de datos
            var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();


            // -----------------------
            // 1. CREAR DEPARTAMENTOS
            // -----------------------
            if (!dbContext.Departments.Any())
            {
                dbContext.Departments.AddRange(
                    new Department { Name = "Information Systems", ShortName = "IT" },
                    new Department { Name = "Human Resources", ShortName = "HR" },
                    new Department { Name = "Engineering", ShortName = "EN" },
                    new Department { Name = "Quality Assurance", ShortName = "QA" },
                    new Department { Name = "Quality Control", ShortName = "QC" },
                    new Department { Name = "Production", ShortName = "PR" },
                    new Department { Name = "Logistics And Warehouse", ShortName = "WH" },
                    new Department { Name = "Maintenance", ShortName = "MT" },
                    new Department { Name = "Import Export", ShortName = "IE" },
                    new Department { Name = "Finance Accounting", ShortName = "FI" }
                );

                await dbContext.SaveChangesAsync();
            }

            // Obtener los departamentos de la base de datos para usar sus ShortName
            var departments = await dbContext.Departments.ToListAsync();


            // -----------------------
            // 2. CREAR ROLES
            // -----------------------
            string[] roles = { "Admin", "Manager", "Supervisor", "Support", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }


            


            // -----------------------
            // 3. CREAR ADMIN
            // -----------------------
            string adminEmail = "admin@ticket.com";
            string adminPassword = "Admin123.";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            var itDepartment = departments.FirstOrDefault(d => d.ShortName == "IT");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "System",
                    LastName = "Admin",
                    DepartmentId = itDepartment?.Id
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (!result.Succeeded)
                    return;
            }

            // 🔥 IMPORTANTE: SIEMPRE asignar roles
            foreach (var role in roles)
            {
                if (!await userManager.IsInRoleAsync(adminUser, role))
                {
                    await userManager.AddToRoleAsync(adminUser, role);
                }
            }


            await SeedDepartmentUsersAsync(userManager, roleManager, departments);




                        //fin del metodo
        }




        //Metodo para Crear Usuarios Administradores de Departamentos
        private static async Task SeedDepartmentUsersAsync(UserManager<ApplicationUser> userManager,
                RoleManager<IdentityRole> roleManager,
                List<Department> departments)
        {


            ApplicationUser userToAssign;

            // -----------------------
            // 4. CREAR USUARIOS POR DEPARTAMENTO 🚀 (NUEVO)
            // -----------------------
            // Definimos qué tipo de usuarios queremos crear por cada departamento.
            // En este ejemplo crearemos un "Manager" y un "User" común para cada uno.
            string[] rolesToCreatePerDept = { "Admin", "Manager" };
            string genericPassword = "Password123.";

            foreach (var dept in departments)
            {
                foreach (var roleType in rolesToCreatePerDept)
                {
                    // Ejemplo de Correo: hr.manager@ticket.com o it.user@ticket.com
                    string userEmail = $"{dept.ShortName.ToLower()}.{roleType.ToLower()}@ticket.com";

                    // Verificar si el usuario ya existe para no duplicarlo
                    var existingUser = await userManager.FindByEmailAsync(userEmail);

                    if (existingUser == null)
                    {
                        var newDeptUser = new ApplicationUser
                        {
                            UserName = userEmail,
                            Email = userEmail,
                            EmailConfirmed = true,
                            FirstName = dept.ShortName,   // Ej: HR
                            LastName = roleType,          // Ej: Manager
                            DepartmentId = dept.Id        // Asignamos su FK correspondiente
                        };

                        var createResult = await userManager.CreateAsync(newDeptUser, genericPassword);

                        if (createResult.Succeeded)
                        {


                            /*
                            if (!await userManager.IsInRoleAsync(newDeptUser, roleType))
                            {
                                await userManager.AddToRoleAsync(newDeptUser, roleType);
                            }
                            */
                            
                            // OPCIONAL: Si también quieres que tengan el rol global ("Manager" o "User") 
                            // descomenta las siguientes líneas:
                            // if (await roleManager.RoleExistsAsync(roleType))
                            // {
                            //     await userManager.AddToRoleAsync(newDeptUser, roleType);
                            // }
                        }

                        userToAssign = newDeptUser;
                    }else
                    {
                        userToAssign = existingUser;
                    }


                    // Construimos el nombre del rol específico (Ej: "HR_Manager" o "HR_User")
                    //string specificDeptRole = $"{dept.ShortName}_{roleType}";
                    string specificDeptRole = roleType;

                    // El Rol Existe en AspNetRoles ?
                    if (await roleManager.RoleExistsAsync(specificDeptRole))
                    {
                        //Agregamos la Relacion en AspNetUserRoles
                        await userManager.AddToRoleAsync(userToAssign, specificDeptRole);
                    }


                } //end foreach2
            }//end foreach1
        }//end func







            //End

    }
}
