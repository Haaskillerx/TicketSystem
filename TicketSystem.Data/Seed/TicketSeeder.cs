using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TicketSystem.Data.Data;
using TicketSystem.Models.Identity;
using TicketSystem.Models.Tickets;

namespace TicketSystem.Data.Seed
{
    public class TicketSeeder
    {


        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            //base de datos
            var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

            await SeedTicketStatusAsync(dbContext);
            await SeedTicketPriorityAsync(dbContext);
            await SeedTicketCategoryAsync(dbContext);



        }



        //TicketSTATUS
        public static async Task SeedTicketStatusAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.TicketStatuses.Any())
            {
                var statuses = new List<TicketStatus>
                {
                    new TicketStatus { Name = "Open" },
                    new TicketStatus { Name = "In Progress" },
                    new TicketStatus { Name = "Pending" },
                    new TicketStatus { Name = "Resolved" },
                    new TicketStatus { Name = "Closed" },
                    new TicketStatus { Name = "Cancelled" }
                };


                await dbContext.TicketStatuses.AddRangeAsync(statuses);
                await dbContext.SaveChangesAsync();
            }
        }


        //Priority
        public static async Task SeedTicketPriorityAsync(ApplicationDbContext dbContext)
        {
            if (await dbContext.TicketPriorities.AnyAsync())
            return;

                var priorities = new List<TicketPriority>
                {
                new TicketPriority { Name = "Low" },
                new TicketPriority { Name = "Medium" },
                new TicketPriority { Name = "High" },
                new TicketPriority { Name = "Critical" }
                };

            await dbContext.TicketPriorities.AddRangeAsync(priorities);
            await dbContext.SaveChangesAsync();
        }


        public static async Task SeedTicketCategoryAsync(ApplicationDbContext dbContext)
        {
            //if (await dbContext.TicketCategories.AnyAsync())
             //   return;

            //Departamentos
            var Department_IT = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "IT");
            var Department_HR = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "HR");
            var Department_EN = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "EN");
            var Department_QA = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "QA");
            var Department_QC = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "QC");
            var Department_PR = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "PR");
            var Department_WH = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "WH");
            var Department_MT = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "MT");
            var Department_IE = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "IE");
            var Department_FI = await dbContext.Departments.FirstOrDefaultAsync(d => d.ShortName == "FI");

            var categories = new List<TicketCategory>
            {
                // IT
                new TicketCategory { Name = "Software Issue", DepartmentId = Department_IT.Id },
                new TicketCategory { Name = "Hardware Issue", DepartmentId = Department_IT.Id },
                new TicketCategory { Name = "Printer Issue", DepartmentId = Department_IT.Id },
                new TicketCategory { Name = "User Access Request", DepartmentId = Department_IT.Id },
                new TicketCategory { Name = "Password Reset", DepartmentId = Department_IT.Id },
                new TicketCategory { Name = "Email Issue", DepartmentId = Department_IT.Id },
                new TicketCategory { Name = "ERP System Support", DepartmentId = Department_IT.Id },
                new TicketCategory { Name = "Application Support", DepartmentId = Department_IT.Id },
                new TicketCategory { Name = "New Equipment Request", DepartmentId = Department_IT.Id },
                new TicketCategory { Name = "Software Installation", DepartmentId = Department_IT.Id },
           

                // HR
                new TicketCategory { Name = "Employee Onboarding", DepartmentId = Department_HR.Id },
                new TicketCategory { Name = "Employee Offboarding", DepartmentId = Department_HR.Id },
                new TicketCategory { Name = "Benefits Inquiry", DepartmentId = Department_HR.Id },
                new TicketCategory { Name = "Payroll Issue", DepartmentId = Department_HR.Id },
                new TicketCategory { Name = "Training Request", DepartmentId = Department_HR.Id },
                new TicketCategory { Name = "Recruitment Request", DepartmentId = Department_HR.Id },
                new TicketCategory { Name = "Policy Clarification", DepartmentId = Department_HR.Id },
                new TicketCategory { Name = "Employee Relations", DepartmentId = Department_HR.Id },
                new TicketCategory { Name = "Attendance Issue", DepartmentId = Department_HR.Id },
                new TicketCategory { Name = "Performance Review Support", DepartmentId = Department_HR.Id },

                // EN
                new TicketCategory { Name = "Process Improvement", DepartmentId = Department_EN.Id },
                new TicketCategory { Name = "Equipment Modification", DepartmentId = Department_EN.Id },
                new TicketCategory { Name = "Automation Request", DepartmentId = Department_EN.Id },
                new TicketCategory { Name = "New Project", DepartmentId = Department_EN.Id },
                new TicketCategory { Name = "Design Change", DepartmentId = Department_EN.Id },
                new TicketCategory { Name = "Technical Investigation", DepartmentId = Department_EN.Id },
                new TicketCategory { Name = "Product Development", DepartmentId = Department_EN.Id },
                new TicketCategory { Name = "Manufacturing Support", DepartmentId = Department_EN.Id },
                new TicketCategory { Name = "Root Cause Analysis", DepartmentId = Department_EN.Id },
                new TicketCategory { Name = "Cost Reduction Initiative", DepartmentId = Department_EN.Id },


                // QA
                new TicketCategory { Name = "Audit Finding", DepartmentId = Department_QA.Id },
                new TicketCategory { Name = "Quality System Issue", DepartmentId = Department_QA.Id },
                new TicketCategory { Name = "Procedure Update", DepartmentId = Department_QA.Id },
                new TicketCategory { Name = "Documentation Review", DepartmentId = Department_QA.Id },
                new TicketCategory { Name = "Customer Complaint Investigation", DepartmentId = Department_QA.Id },
                new TicketCategory { Name = "Supplier Quality Issue", DepartmentId = Department_QA.Id },
                new TicketCategory { Name = "Internal Audit Request", DepartmentId = Department_QA.Id },
                new TicketCategory { Name = "Compliance Review", DepartmentId = Department_QA.Id },

                // QC
                new TicketCategory { Name = "Product Inspection", DepartmentId = Department_QC.Id },
                new TicketCategory { Name = "Incoming Material Inspection", DepartmentId = Department_QC.Id },
                new TicketCategory { Name = "Testing Request", DepartmentId = Department_QC.Id },
                new TicketCategory { Name = "Measurement Equipment Issue", DepartmentId = Department_QC.Id },
                new TicketCategory { Name = "Calibration Request", DepartmentId = Department_QC.Id },
                new TicketCategory { Name = "Product Hold", DepartmentId = Department_QC.Id },
                new TicketCategory { Name = "Sample Evaluation", DepartmentId = Department_QC.Id },
                new TicketCategory { Name = "Laboratory Analysis", DepartmentId = Department_QC.Id },


                // PR
                new TicketCategory { Name = "Production Line Issue", DepartmentId = Department_PR.Id },
                new TicketCategory { Name = "Machine Downtime", DepartmentId = Department_PR.Id },
                new TicketCategory { Name = "Production Schedule Change", DepartmentId = Department_PR.Id },
                new TicketCategory { Name = "Material Shortage", DepartmentId = Department_PR.Id },
                new TicketCategory { Name = "Work Instruction Issue", DepartmentId = Department_PR.Id },
                new TicketCategory { Name = "Process Deviation", DepartmentId = Department_PR.Id },
                new TicketCategory { Name = "Productivity Improvement", DepartmentId = Department_PR.Id },
                new TicketCategory { Name = "Scrap Investigation", DepartmentId = Department_PR.Id },
                new TicketCategory { Name = "Shift Support Request", DepartmentId = Department_PR.Id },
                new TicketCategory { Name = "Production Planning Issue", DepartmentId = Department_PR.Id },

                // WH
                new TicketCategory { Name = "Inventory Discrepancy", DepartmentId = Department_WH.Id },
                new TicketCategory { Name = "Stock Adjustment Request", DepartmentId = Department_WH.Id },
                new TicketCategory { Name = "Material Receiving Issue", DepartmentId = Department_WH.Id },
                new TicketCategory { Name = "Material Shipment Issue", DepartmentId = Department_WH.Id },
                new TicketCategory { Name = "Warehouse Equipment Issue", DepartmentId = Department_WH.Id },
                new TicketCategory { Name = "Cycle Count Investigation", DepartmentId = Department_WH.Id },
                new TicketCategory { Name = "Material Transfer Request", DepartmentId = Department_WH.Id },
                new TicketCategory { Name = "Packaging Issue", DepartmentId = Department_WH.Id },
                new TicketCategory { Name = "Storage Location Issue", DepartmentId = Department_WH.Id },
                new TicketCategory { Name = "Transportation Issue", DepartmentId = Department_WH.Id },

                // MT
                new TicketCategory { Name = "Corrective Maintenance", DepartmentId = Department_MT.Id },
                new TicketCategory { Name = "Preventive Maintenance", DepartmentId = Department_MT.Id },
                new TicketCategory { Name = "Predictive Maintenance", DepartmentId = Department_MT.Id },
                new TicketCategory { Name = "Emergency Breakdown", DepartmentId = Department_MT.Id },
                new TicketCategory { Name = "Equipment Inspection", DepartmentId = Department_MT.Id },
                new TicketCategory { Name = "Utility System Issue", DepartmentId = Department_MT.Id },
                new TicketCategory { Name = "Spare Parts Request", DepartmentId = Department_MT.Id },
                new TicketCategory { Name = "Safety Repair", DepartmentId = Department_MT.Id },
                new TicketCategory { Name = "Calibration Support", DepartmentId = Department_MT.Id },
                new TicketCategory { Name = "Facility Maintenance", DepartmentId = Department_MT.Id },

                // IE
                new TicketCategory { Name = "Customs Documentation", DepartmentId = Department_IE.Id },
                new TicketCategory { Name = "Import Shipment Issue", DepartmentId = Department_IE.Id },
                new TicketCategory { Name = "Export Shipment Issue", DepartmentId = Department_IE.Id },
                new TicketCategory { Name = "Tariff Classification", DepartmentId = Department_IE.Id },
                new TicketCategory { Name = "Customs Hold", DepartmentId = Department_IE.Id },
                new TicketCategory { Name = "Freight Coordination", DepartmentId = Department_IE.Id },
                new TicketCategory { Name = "Trade Compliance Review", DepartmentId = Department_IE.Id },
                new TicketCategory { Name = "Certificate of Origin Request", DepartmentId = Department_IE.Id },
                new TicketCategory { Name = "Import Permit Request", DepartmentId = Department_IE.Id },
                new TicketCategory { Name = "Export Documentation Request", DepartmentId = Department_IE.Id },

                // FI
                new TicketCategory { Name = "Invoice Issue", DepartmentId = Department_FI.Id },
                new TicketCategory { Name = "Purchase Order Review", DepartmentId = Department_FI.Id },
                new TicketCategory { Name = "Payment Request", DepartmentId = Department_FI.Id },
                new TicketCategory { Name = "Vendor Account Issue", DepartmentId = Department_FI.Id },
                new TicketCategory { Name = "Customer Billing Issue", DepartmentId = Department_FI.Id },
                new TicketCategory { Name = "Budget Request", DepartmentId = Department_FI.Id },
                new TicketCategory { Name = "Cost Analysis Request", DepartmentId = Department_FI.Id },
                new TicketCategory { Name = "Expense Reimbursement", DepartmentId = Department_FI.Id },
                new TicketCategory { Name = "Financial Report Request", DepartmentId = Department_FI.Id },
                new TicketCategory { Name = "Fixed Asset Request", DepartmentId = Department_FI.Id }


            };

            // Obtener categorías existentes
            var existingCategories = await dbContext.TicketCategories
                .Select(c => new
                {
                    c.Name,
                    c.DepartmentId
                })
                .ToListAsync();

            // Filtrar solo las que no existan
            var categoriesToAdd = categories
                .Where(c => !existingCategories.Any(ec =>
                    ec.Name == c.Name &&
                    ec.DepartmentId == c.DepartmentId))
                .ToList();

            if (categoriesToAdd.Any())
            {
                await dbContext.TicketCategories.AddRangeAsync(categoriesToAdd);
                await dbContext.SaveChangesAsync();
            }




            //await dbContext.TicketCategories.AddRangeAsync(categories);
            //await dbContext.SaveChangesAsync();
        }



        //END Class
    }
    }
