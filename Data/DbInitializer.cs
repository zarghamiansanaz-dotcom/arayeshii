using LavazemArayeshi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LavazemArayeshi.Data
{
    public static class DbInitializer
    {
        // این متد در Program.cs هنگام اجرای برنامه صدا زده می‌شود
        // دیتابیس را می‌سازد، مهاجرت‌ها را اعمال می‌کند و یک کاربر ادمین + چند داده نمونه ایجاد می‌کند
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            // ساخت نقش ادمین
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // ساخت کاربر ادمین پیش فرض
            const string adminEmail = "admin@shop.com";
            const string adminPassword = "Admin@123";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // داده های نمونه فقط اگر دیتابیس خالی باشد اضافه می شوند
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { CategoryTitle = "لوازم آرایش صورت" },
                    new Category { CategoryTitle = "لوازم آرایش چشم و ابرو" },
                    new Category { CategoryTitle = "لوازم آرایش لب" },
                    new Category { CategoryTitle = "محصولات مراقبت پوست" },
                    new Category { CategoryTitle = "عطر و ادکلن" },
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();

                var products = new List<Product>
                {
                    new Product
                    {
                        CategoryId = categories[0].CategoryId,
                        Title = "کرم پودر میبلین",
                        ShortDescription = "کرم پودر بادوام و پوشش طبیعی",
                        Text = "کرم پودر میبلین با پوشش طبیعی و ماندگاری بالا، مناسب انواع پوست.",
                        Price = 450000,
                        Count = 20,
                        Image = "no-image.png",
                        ShowSlider = true,
                        Visit = 12
                    },
                    new Product
                    {
                        CategoryId = categories[1].CategoryId,
                        Title = "ریمل حجم دهنده",
                        ShortDescription = "ریمل ضدآب با حجم دهی بالا",
                        Text = "ریمل ضدآب با فرمول مخصوص حجم دهی به مژه ها بدون بهم چسبیدگی.",
                        Price = 210000,
                        Count = 35,
                        Image = "no-image.png",
                        ShowSlider = true,
                        Visit = 25
                    },
                    new Product
                    {
                        CategoryId = categories[2].CategoryId,
                        Title = "رژ لب مات",
                        ShortDescription = "رژ لب مات و ماندگار",
                        Text = "رژ لب مات با پوشش دهی بالا و ماندگاری طولانی مدت روی لب.",
                        Price = 180000,
                        Count = 40,
                        Image = "no-image.png",
                        ShowSlider = true,
                        Visit = 8
                    },
                    new Product
                    {
                        CategoryId = categories[3].CategoryId,
                        Title = "کرم مرطوب کننده",
                        ShortDescription = "کرم مرطوب کننده روزانه پوست",
                        Text = "کرم مرطوب کننده مناسب استفاده روزانه برای انواع پوست.",
                        Price = 320000,
                        Count = 15,
                        Image = "no-image.png",
                        ShowSlider = false,
                        Visit = 5
                    },
                };
                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }

            if (!await context.ContactUsList.AnyAsync())
            {
                context.ContactUsList.Add(new ContactUs { Tell = 2188776655, Mobile = "09121234567" });
                await context.SaveChangesAsync();
            }

            if (!await context.AboutUsList.AnyAsync())
            {
                context.AboutUsList.Add(new AboutUs
                {
                    Tell = 2188776655,
                    Address = "تهران، خیابان ولیعصر، فروشگاه لوازم آرایشی",
                    Description = "فروشگاه اینترنتی لوازم آرایشی، ارائه دهنده محصولات آرایشی و بهداشتی اورجینال با بهترین قیمت."
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
