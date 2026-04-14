//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using eShop.Core.Entities.Categories;
//using eShop.Core.Entities.Common;
//using eShop.Core.Entities.Identity;
//using eShop.Core.Entities.Orders;
//using eShop.Core.Entities.Products;
//using eShop.Core.Entities.Products.Comments;
//using eShop.Core.Entities.SubscribeOffers;
//using eShop.Core.Statics;

//namespace eShop.Infrastructure.Persistence.SeedData
//{
//    public static class FullSeedData
//    {
//        public static async Task SeedFullDataAsync(
//            AppDBContext context,
//            UserManager<ApplicationUser> userManager)
//        {
//           // if (await context.Products.AnyAsync()) return;

//            const string pwd = "Test@1234";

//            // ── SEED ROLES ─────────────────────────────────────────────
//            var roles = new[] { "Vender", "User" };
//            foreach (var roleName in roles)
//            {
//                if (!await context.Roles.AnyAsync(r => r.Name == roleName))
//                {
//                    context.Roles.Add(new IdentityRole(roleName)
//                    {
//                        Id = Guid.NewGuid().ToString(),
//                        NormalizedName = roleName.ToUpperInvariant()
//                    });
//                }
//            }
//            await context.SaveChangesAsync();

//            // ── CATEGORIES ─────────────────────────────────────────────────
//            var cats = new List<Category>
//            {
//                new("Electronics", "هواتف ولاب توب وأجهزة إلكترونية", "📱", "https://images.unsplash.com/photo-1498049794561-7780e7231661?w=800"),
//                new("Fashion", "ملابس وأحذية واكسسوارات", "👕", "https://images.unsplash.com/photo-1445205170230-053b83016050?w=800"),
//                new("Home & Kitchen", "أثاث وأجهزة منزلية", "🏠", "https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=800"),
//                new("Sports", "معدات رياضية وفيتنس", "⚽", "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800"),
//                new("Books", "كتب وروايات ومراجع", "📚", "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=800"),
//                new("Beauty", "عناية بالبشرة والعطور", "💄", "https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=800"),
//                new("Toys & Games", "ألعاب أطفال وعائلية", "🧸", "https://images.unsplash.com/photo-1558060370-d644479cb6f7?w=800"),
//                new("Automotive", "إكسسوارات وأدوات السيارات", "🚗", "https://images.unsplash.com/photo-1492144534655-ae79c964c9d7?w=800"),
//                new("Gaming", "أجهزة وإكسسوارات الألعاب", "🎮", "https://images.unsplash.com/photo-1612287230202-1ff1d85d1bdf?w=800"),
//                new("Smart Home", "أجهزة المنزل الذكي", "🏡", "https://images.unsplash.com/photo-1558618047-3c8c76ca5d8e?w=800"),
//            };
//            await context.categories.AddRangeAsync(cats);

//            // ── RESOURCES ──────────────────────────────────────────────────
//            var ress = new List<Resources>
//            {
//                new("https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=800", true),
//                new("https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=800", true),
//                new("https://images.unsplash.com/photo-1610945415295-d9bbf067e59c?w=800", true),
//                new("https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=800", true),
//                new("https://images.unsplash.com/photo-1546868871-7041f2a55e12?w=800", true),
//                new("https://images.unsplash.com/photo-1484704849700-f032a568e944?w=800", true),
//                new("https://images.unsplash.com/photo-1593642634367-d91a135587b5?w=800", true),
//                new("https://images.unsplash.com/photo-1488590528505-98d2b5aba04b?w=800", true),
//                new("https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=800", true),
//                new("https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=800", true),
//                new("https://images.unsplash.com/photo-1595950653106-6c9ebd614d3a?w=800", true),
//                new("https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=800", true),
//                new("https://images.unsplash.com/photo-1541099649105-f69ad21f3246?w=800", true),
//                new("https://images.unsplash.com/photo-1591047139829-d91aecb6caea?w=800", true),
//                new("https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=800", true),
//                new("https://images.unsplash.com/photo-1585515320310-259814833e62?w=800", true),
//                new("https://images.unsplash.com/photo-1528735602780-2552fd46c7af?w=800", true),
//                new("https://images.unsplash.com/photo-1518455027359-f3f8164ba6bd?w=800", true),
//                new("https://images.unsplash.com/photo-1517836357463-d25dfeac3438?w=800", true),
//                new("https://images.unsplash.com/photo-1575052814086-f385e2e2ad1b?w=800", true),
//                new("https://images.unsplash.com/photo-1552674605-db6ffd4facb5?w=800", true),
//                new("https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=800", true),
//                new("https://images.unsplash.com/photo-1512820790803-83ca734da794?w=800", true),
//                new("https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=800", true),
//                new("https://images.unsplash.com/photo-1631730486572-226d1f595058?w=800", true),
//                new("https://images.unsplash.com/photo-1558060370-d644479cb6f7?w=800", true),
//                new("https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=800", true),
//                new("https://images.unsplash.com/photo-1492144534655-ae79c964c9d7?w=800", true),
//                new("https://images.unsplash.com/photo-1504222490345-c075b7a1d3e3?w=800", true),
//                new("https://images.unsplash.com/photo-1612287230202-1ff1d85d1bdf?w=800", true),
//                new("https://images.unsplash.com/photo-1558618047-3c8c76ca5d8e?w=800", true),
//                new("https://images.unsplash.com/photo-1574144611937-0df059b5ef3e?w=800", true),
//                new("https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800", true),
//                new("https://images.unsplash.com/photo-1585386959984-a4155224a1ad?w=800", true),
//                new("https://images.unsplash.com/photo-1543512214-318c7553f230?w=800", true),
//                new("https://images.unsplash.com/photo-1526170375885-4d8ecf77b99f?w=800", true),
//                new("https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800", true),
//                new("https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=800", true),
//                new("https://images.unsplash.com/photo-1560769629-975ec94e6a86?w=800", true),
//                new("https://images.unsplash.com/photo-1491553895911-0055eca6402d?w=800", true),
//                new("https://images.unsplash.com/photo-1607082348824-0a96f2a4b9da?w=800", true),
//                new("https://images.unsplash.com/photo-1583394838336-acd977736f90?w=800", true),
//                new("https://images.unsplash.com/photo-1601784551446-20c9e07cdbdb?w=800", true),
//                new("https://images.unsplash.com/photo-1585565804872-a8be6e64b2bc?w=800", true),
//                new("https://images.unsplash.com/photo-1599566150163-29194dcaad36?w=800", true),
//                new("https://images.unsplash.com/photo-1607082349566-187342175e2f?w=800", true),
//                new("https://images.unsplash.com/photo-1620712943543-bcc4688e7485?w=800", true),
//                new("https://images.unsplash.com/photo-1593078166039-c9878df5c520?w=800", true),
//                new("https://images.unsplash.com/photo-1525904097878-94fb15835963?w=800", true),
//                new("https://images.unsplash.com/photo-1614680376573-df3480f0c6ff?w=800", true),
//            };
//            await context.Resources.AddRangeAsync(ress);
//            await context.SaveChangesAsync();

//            // ── USERS ──────────────────────────────────────────────────────
//            async Task<ApplicationUser> MakeUser(string email, string name, string phone, string role, string? storeName = null, string? storeDesc = null, string? city = null, bool isApproved = false)
//            {
//                var u = new ApplicationUser(email, name)
//                {
//                    PhoneNumber = phone,
//                    EmailConfirmed = true,
//                    PhoneNumberConfirmed = true,
//                    SecurityStamp = Guid.NewGuid().ToString()
//                };

//                var result = await userManager.CreateAsync(u, pwd);
//                if (!result.Succeeded)
//                    throw new Exception($"Failed to create user {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");

//                await userManager.AddToRoleAsync(u, role);

//                if (role == "Vender" && storeName != null)
//                {
//                    var vp = new VendorProfile(u, storeName)
//                    {
//                        IsApproved = isApproved,
//                        Description = storeDesc,
//                        PhoneNumber = phone,
//                        Location = city
//                    };
//                    u.VendorProfile = vp;
//                    context.Set<VendorProfile>().Add(vp); // ده بس اللي لازم يبقى لأنه مش بيتعمل جوا Constructor الـ User
//                }

//                // تم شيل الـ Add للـ Cart والـ Wishlist عشان الـ EF Core بيضيفهم تلقائياً

//                return u;
//            }

//            // Vendors
//            var v1 = await MakeUser("ahmed.tech@swift.com", "Ahmed Electronics", "01001234501", "Vender", "Ahmed Electronics Store", "أفضل متجر إلكترونيات في مصر", "القاهرة", true);
//            var v2 = await MakeUser("sara.fashion@swift.com", "Sara Fashion", "01001234502", "Vender", "Sara Fashion Boutique", "أحدث صيحات الموضة العالمية", "الإسكندرية", true);
//            var v3 = await MakeUser("omar.home@swift.com", "Omar Home", "01001234503", "Vender", "Omar Home & Kitchen", "كل ما تحتاجه لمنزل مثالي", "الجيزة", true);
//            var v4 = await MakeUser("karim.sports@swift.com", "Karim Sports", "01001234504", "Vender", "Karim Sports Gear", "معدات رياضية احترافية", "المنصورة", true);
//            var v5 = await MakeUser("nour.books@swift.com", "Nour Books", "01001234505", "Vender", "Nour Books & Beauty", "كتب مختارة وعناية بالبشرة", "طنطا", true);
//            var v6 = await MakeUser("mostafa.auto@swift.com", "Mostafa Auto", "01001234506", "Vender", "Mostafa Auto & Toys", "إكسسوارات سيارات وألعاب أطفال", "أسيوط", true);
//            var v7 = await MakeUser("layla.gaming@swift.com", "Layla Gaming", "01001234507", "Vender", "Layla Gaming World", "عالم الألعاب الإلكترونية", "الأقصر", true);
//            var v8 = await MakeUser("hassan.smart@swift.com", "Hassan Smart Home", "01001234508", "Vender", "Hassan Smart Home", "حوّل منزلك إلى منزل ذكي", "الفيوم", true);
//            var v9 = await MakeUser("mona.beauty@swift.com", "Mona Beauty", "01001234509", "Vender", "Mona Beauty Store", "جمالك يستحق الأفضل", "سوهاج", true);
//            var v10 = await MakeUser("ali.phones@swift.com", "Ali Phone Store", "01001234510", "Vender", "Ali Phone Store", "أحدث الهواتف بضمان حقيقي", "الإسماعيلية", true);
//            var v11 = await MakeUser("dina.kids@swift.com", "Dina Kids World", "01001234511", "Vender", "Dina Kids World", "ألعاب آمنة وتعليمية للأطفال", "بور سعيد", true);
//            var v12 = await MakeUser("tarek.kitchen@swift.com", "Tarek Kitchen Pro", "01001234512", "Vender", "Tarek Kitchen Pro", "أجهزة مطبخ احترافية", "دمياط", true);

//            // Buyers
//            var b1 = await MakeUser("mohamed@swift.com", "Mohamed Ali", "01009876501", "User");
//            var b2 = await MakeUser("fatma@swift.com", "Fatma Hassan", "01009876502", "User");
//            var b3 = await MakeUser("youssef@swift.com", "Youssef Khaled", "01009876503", "User");
//            var b4 = await MakeUser("layla2@swift.com", "Layla Ibrahim", "01009876504", "User");
//            var b5 = await MakeUser("khaled@swift.com", "Khaled Samir", "01009876505", "User");

//            await context.SaveChangesAsync();

//            // ── PRODUCTS ───────────────────────────────────────────────────
//            var products = new List<Product>
//            {
//                // ── v1 Ahmed Electronics ───────────────────────────────
//                new("iPhone 16 Pro Max","أحدث هاتف Apple بشريحة A18 Pro وكاميرا 48MP وهيكل تيتانيوم فاخر وشاشة 6.7 بوصة Super Retina XDR.",67999m,45,v1.VendorProfile!,cats[0]){ Brand="Apple",   Sold=22,Thumbnail=ress[0],CreatedAt=DateTime.UtcNow.AddDays(-60) },
//                new("MacBook Pro 16\" M3 Max","لابتوب Apple M3 Max بذاكرة 48GB وتخزين 1TB SSD وشاشة Liquid Retina XDR رائعة.",112000m,15,v1.VendorProfile!,cats[0]){ Brand="Apple",   Sold=8, Thumbnail=ress[1],CreatedAt=DateTime.UtcNow.AddDays(-55) },
//                new("Samsung Galaxy S24 Ultra","هاتف فلاجشيب Samsung بكاميرا 200MP وقلم S-Pen المدمج وشاشة Dynamic AMOLED 2X.",52000m,30,v1.VendorProfile!,cats[0]){ Brand="Samsung", Sold=15,Thumbnail=ress[2],CreatedAt=DateTime.UtcNow.AddDays(-50) },
//                new("Dell XPS 15 OLED","لابتوب Dell بمعالج Intel Core i9 وشاشة 4K OLED وبطاقة رسومات RTX 4060.",38000m,20,v1.VendorProfile!,cats[0]){ Brand="Dell",    Sold=6, Thumbnail=ress[3],CreatedAt=DateTime.UtcNow.AddDays(-45) },
//                new("Sony WH-1000XM5","سماعات لاسلكية Sony بأفضل إلغاء ضوضاء وبطارية 30 ساعة وجودة صوت Hi-Res استثنائية.",8500m,80,v1.VendorProfile!,cats[0]){ Brand="Sony",    Sold=42,Thumbnail=ress[4],CreatedAt=DateTime.UtcNow.AddDays(-40) },
//                new("Apple AirPods Pro 2","سماعات AirPods بإلغاء ضوضاء نشط وصوت Spatial Audio وشريحة H2 الجديدة.",6500m,90,v1.VendorProfile!,cats[0]){ Brand="Apple",   Sold=58,Thumbnail=ress[5],CreatedAt=DateTime.UtcNow.AddDays(-35) },
//                new("iPad Air M2 11\"","تابلت Apple بشريحة M2 وشاشة Liquid Retina 11 بوصة ودعم Apple Pencil Pro.",22000m,40,v1.VendorProfile!,cats[0]){ Brand="Apple",   Sold=19,Thumbnail=ress[6],CreatedAt=DateTime.UtcNow.AddDays(-30) },
//                new("Dell 27\" 4K Gaming Monitor","شاشة ألعاب 4K IPS بمعدل 165Hz وزمن استجابة 1ms وتقنية G-Sync Premium.",12500m,35,v1.VendorProfile!,cats[0]){ Brand="Dell",    Sold=11,Thumbnail=ress[7],CreatedAt=DateTime.UtcNow.AddDays(-25) },
//                new("Logitech MX Keys S","لوحة مفاتيح لاسلكية احترافية بإضاءة خلفية ذكية وعمر بطارية 10 أيام.",2800m,65,v1.VendorProfile!,cats[0]){ Brand="Logitech",Sold=33,Thumbnail=ress[8],CreatedAt=DateTime.UtcNow.AddDays(-20) },
//                new("Anker 736 GaN Charger 100W","شاحن GaN من Anker بقدرة 100W و3 منافذ لشحن هاتفين ولاب توب معاً.",1200m,150,v1.VendorProfile!,cats[0]){ Brand="Anker",    Sold=88,Thumbnail=ress[9],CreatedAt=DateTime.UtcNow.AddDays(-15) },
//                new("Samsung T7 Shield 2TB SSD","هارد ديسك خارجي Samsung بسرعة 1050 MB/s وحماية IP65 ضد الماء والغبار.",1800m,70,v1.VendorProfile!,cats[0]){ Brand="Samsung", Sold=42,Thumbnail=ress[10],CreatedAt=DateTime.UtcNow.AddDays(-12) },
//                new("DJI Mini 4 Pro Drone","طائرة بدون طيار DJI بكاميرا 4K/60fps وتصوير عمودي وتجنب العقبات.",15000m,12,v1.VendorProfile!,cats[0]){ Brand="DJI",     Sold=5, Thumbnail=ress[11],CreatedAt=DateTime.UtcNow.AddDays(-8)  },

//                // ── v10 Ali Phone Store ─────────────────────────────────
//                new("Apple Watch Series 9 GPS","ساعة Apple بشاشة Always-On وميزة Double Tap وتتبع صحي دقيق.",14500m,55,v10.VendorProfile!,cats[0]){ Brand="Apple",   Sold=27,Thumbnail=ress[12],CreatedAt=DateTime.UtcNow.AddDays(-58) },
//                new("Xiaomi 14 Ultra","هاتف Xiaomi بكاميرا Leica وشاشة AMOLED 6.73 بوصة وشحن 90W فائق.",28000m,25,v10.VendorProfile!,cats[0]){ Brand="Xiaomi",  Sold=9, Thumbnail=ress[13],CreatedAt=DateTime.UtcNow.AddDays(-52) },
//                new("Sony PlayStation 5 Slim","جهاز PS5 Slim بتخزين SSD 1TB وذاكرة 16GB وألعاب بجودة 4K.",23000m,18,v10.VendorProfile!,cats[0]){ Brand="Sony",    Sold=14,Thumbnail=ress[14],CreatedAt=DateTime.UtcNow.AddDays(-48) },
//                new("ASUS ROG Phone 8 Pro","هاتف ألعاب بمعالج Snapdragon 8 Gen 3 وشاشة AMOLED 165Hz.",35000m,15,v10.VendorProfile!,cats[0]){ Brand="ASUS",    Sold=7, Thumbnail=ress[15],CreatedAt=DateTime.UtcNow.AddDays(-43) },
//                new("Apple MagSafe Charger 15W","شاحن MagSafe الأصلي 15W للـ iPhone 15/16 بمغناطيس قوي.",800m,200,v10.VendorProfile!,cats[0]){ Brand="Apple",   Sold=120,Thumbnail=ress[16],CreatedAt=DateTime.UtcNow.AddDays(-10) },
//                new("Sony Alpha A7 IV Mirrorless","كاميرا Sony A7 IV بدون مرآة بدقة 33 ميجابكسل.",45000m,8, v10.VendorProfile!,cats[0]){ Brand="Sony",    Sold=3, Thumbnail=ress[17],CreatedAt=DateTime.UtcNow.AddDays(-5)  },

//                // ── v2 Sara Fashion ─────────────────────────────────────
//                new("Nike Air Max 270","حذاء رياضي Nike بوسادة هواء Max Air لأقصى راحة وتصميم أيقوني.",3200m,120,v2.VendorProfile!,cats[1]){ Brand="Nike",    Sold=65,Thumbnail=ress[18],CreatedAt=DateTime.UtcNow.AddDays(-55) },
//                new("Adidas Ultraboost 24","حذاء جري Adidas بتقنية BOOST لطاقة مستدامة في كل خطوة.",2800m,95, v2.VendorProfile!,cats[1]){ Brand="Adidas",  Sold=48,Thumbnail=ress[19],CreatedAt=DateTime.UtcNow.AddDays(-50) },
//                new("Premium Egyptian Cotton T-Shirt","تيشيرت من القطن المصري 100% بخامة فاخرة للارتداء اليومي.",299m,400,v2.VendorProfile!,cats[1]){ Brand="SwiftWear",Sold=145,Thumbnail=ress[20],CreatedAt=DateTime.UtcNow.AddDays(-45) },
//                new("Slim Fit Stretch Jeans","جينز سليم فيت بقماش Stretch مريح وتصميم عصري يناسب كل المناسبات.",750m,200,v2.VendorProfile!,cats[1]){ Brand="SwiftWear",Sold=88,Thumbnail=ress[21],CreatedAt=DateTime.UtcNow.AddDays(-40) },
//                new("Levi's 501 Original Jeans","الجينز الأصلي الأيقوني من Levi's بقصة مستقيمة كلاسيكية.",1200m,150,v2.VendorProfile!,cats[1]){ Brand="Levi's",  Sold=72,Thumbnail=ress[22],CreatedAt=DateTime.UtcNow.AddDays(-35) },
//                new("Winter Puffer Jacket","جاكيت شتوي بحشو ريش طبيعي يحميك من البرد مع تصميم أنيق.",1850m,80, v2.VendorProfile!,cats[1]){ Brand="NorthWarm",Sold=34,Thumbnail=ress[23],CreatedAt=DateTime.UtcNow.AddDays(-30) },
//                new("Converse Chuck Taylor All Star","حذاء كونفرس الكلاسيكي الأيقوني للاستخدام اليومي.",950m,180,v2.VendorProfile!,cats[1]){ Brand="Converse", Sold=91,Thumbnail=ress[24],CreatedAt=DateTime.UtcNow.AddDays(-25) },
//                new("Hoka Clifton 9 Running Shoes","حذاء جري Hoka بوسادة CMEVA الفائقة لحماية المفاصل.",2600m,65, v2.VendorProfile!,cats[1]){ Brand="Hoka",     Sold=31,Thumbnail=ress[25],CreatedAt=DateTime.UtcNow.AddDays(-20) },
//                new("Rimowa Original Cabin Luggage","حقيبة سفر ألومنيوم خفيفة مع عجلات 360 درجة وقفل TSA.",12000m,12,v2.VendorProfile!,cats[1]){ Brand="Rimowa",   Sold=4, Thumbnail=ress[26],CreatedAt=DateTime.UtcNow.AddDays(-6)  },

//                // ── v3 Omar Home & Kitchen ─────────────────────────────
//                new("Nespresso Vertuo Plus","ماكينة قهوة Nespresso بتقنية Centrifusion وضغط 19 بار.",4500m,55,v3.VendorProfile!,cats[2]){ Brand="Nespresso", Sold=29,Thumbnail=ress[27],CreatedAt=DateTime.UtcNow.AddDays(-53) },
//                new("Vitamix 5200 Blender","خلاط احترافي بمحرك 2.2 حصان يطحن أي شيء مع ضمان 7 سنوات.",6800m,30,v3.VendorProfile!,cats[2]){ Brand="Vitamix",   Sold=12,Thumbnail=ress[28],CreatedAt=DateTime.UtcNow.AddDays(-48) },
//                new("Philips Hue Starter Kit","مجموعة إضاءة ذكية 3 لمبات مع Bridge بألوان 16 مليون لون.",1800m,120,v3.VendorProfile!,cats[2]){ Brand="Philips",   Sold=54,Thumbnail=ress[29],CreatedAt=DateTime.UtcNow.AddDays(-43) },
//                new("Dyson V15 Detect Cordless","مكنسة لاسلكية Dyson بليزر يكشف الغبار وشفط يدوم 60 دقيقة.",12000m,25,v3.VendorProfile!,cats[2]){ Brand="Dyson",     Sold=8, Thumbnail=ress[30],CreatedAt=DateTime.UtcNow.AddDays(-38) },
//                new("KitchenAid Stand Mixer 5Qt","خلاط طاولة احترافي بسرعات 10 متدرجة ووعاء ستانلس 5 لتر.",8500m,20,v3.VendorProfile!,cats[2]){ Brand="KitchenAid",Sold=6,Thumbnail=ress[31],CreatedAt=DateTime.UtcNow.AddDays(-33) },
//                new("Stanley Quencher 40oz","كوب Stanley 40oz معزول يحافظ على البرودة يومين كاملين.",750m,300,v3.VendorProfile!,cats[2]){ Brand="Stanley",   Sold=185,Thumbnail=ress[32],CreatedAt=DateTime.UtcNow.AddDays(-28) },
//                new("IKEA MALM Bed Frame King","سرير IKEA MALM بإطار خشبي متين وتصميم سكاندنافي أنيق.",3200m,40,v3.VendorProfile!,cats[2]){ Brand="IKEA",      Sold=15,Thumbnail=ress[33],CreatedAt=DateTime.UtcNow.AddDays(-23) },

//                // ── v12 Tarek Kitchen Pro ───────────────────────────────
//                new("Instant Pot Duo 7-in-1","قدر ضغط كهربائي 7 في 1 بسعة 6 لتر وبرامج طهي تلقائية.",1500m,90,v12.VendorProfile!,cats[2]){ Brand="Instant Pot",Sold=41,Thumbnail=ress[34],CreatedAt=DateTime.UtcNow.AddDays(-20) },
//                new("Cuisinart 14-Cup Food Processor","معالج طعام Cuisinart بسعة 14 كوب و12 إعداد.",3500m,30,v12.VendorProfile!,cats[2]){ Brand="Cuisinart",  Sold=9, Thumbnail=ress[35],CreatedAt=DateTime.UtcNow.AddDays(-38) },
//                new("Le Creuset Dutch Oven 5.5Qt","قدر Le Creuset بالحديد المصبوب والمينا الفرنسي.",8500m,20,v12.VendorProfile!,cats[2]){ Brand="Le Creuset", Sold=6, Thumbnail=ress[36],CreatedAt=DateTime.UtcNow.AddDays(-33) },
//                new("Breville Barista Express","ماكينة إسبريسو بمطحنة مدمجة وضغط 9 بار وتحكم كامل.",12000m,18,v12.VendorProfile!,cats[2]){ Brand="Breville",   Sold=8, Thumbnail=ress[37],CreatedAt=DateTime.UtcNow.AddDays(-28) },
//                new("Wüsthof Classic Chef Knife","سكين طاهٍ احترافي 8 بوصة بفولاذ ألماني X50CrMoV15.",2200m,45,v12.VendorProfile!,cats[2]){ Brand="Wüsthof",   Sold=14,Thumbnail=ress[38],CreatedAt=DateTime.UtcNow.AddDays(-18) },
//                new("Air Fryer 6L Digital","قلاية هوائية رقمية 6 لتر بتسعة برامج طبخ مسبقة الضبط.",1200m,110,v12.VendorProfile!,cats[2]){ Brand="Xiaomi",    Sold=67,Thumbnail=ress[39],CreatedAt=DateTime.UtcNow.AddDays(-14) },
//                new("SMEG Retro Kettle 1.7L","غلاية مياه SMEG بتصميم كلاسيكي أيقوني.",1800m,50,v12.VendorProfile!,cats[2]){ Brand="SMEG",      Sold=22,Thumbnail=ress[40],CreatedAt=DateTime.UtcNow.AddDays(-4)  },

//                // ── v4 Karim Sports ────────────────────────────────────
//                new("Bowflex SelectTech 552 Dumbbells","أثقال قابلة للضبط من 2 إلى 24 كيلو لكل جانب.",3200m,45,v4.VendorProfile!,cats[3]){ Brand="Bowflex",   Sold=17,Thumbnail=ress[41],CreatedAt=DateTime.UtcNow.AddDays(-50) },
//                new("Manduka PRO Yoga Mat","حصيرة يوغا مضادة للانزلاق بسماكة 6mm مع ضمان مدى الحياة.",850m,180,v4.VendorProfile!,cats[3]){ Brand="Manduka",   Sold=95,Thumbnail=ress[42],CreatedAt=DateTime.UtcNow.AddDays(-45) },
//                new("Asics Gel-Kayano 30","حذاء جري بتقنية GEL لامتصاص الصدمات ودعم القدم الكامل.",2400m,70,v4.VendorProfile!,cats[3]){ Brand="Asics",     Sold=38,Thumbnail=ress[43],CreatedAt=DateTime.UtcNow.AddDays(-40) },
//                new("Garmin Forerunner 265","ساعة جري بشاشة AMOLED وتتبع GPS وتحليل أداء متقدم.",9500m,30,v4.VendorProfile!,cats[3]){ Brand="Garmin",    Sold=12,Thumbnail=ress[44],CreatedAt=DateTime.UtcNow.AddDays(-35) },
//                new("TRX Home2 Training System","نظام تمرين TRX بوزن الجسم مع أكثر من 300 تمرين.",1800m,60,v4.VendorProfile!,cats[3]){ Brand="TRX",       Sold=24,Thumbnail=ress[45],CreatedAt=DateTime.UtcNow.AddDays(-30) },
//                new("Decathlon Basketball Size 7","كرة سلة رسمية مقاس 7 بجودة تنافس معايير FIBA.",450m,200,v4.VendorProfile!,cats[3]){ Brand="Decathlon",  Sold=110,Thumbnail=ress[46],CreatedAt=DateTime.UtcNow.AddDays(-25) },
//                new("Nike Pro Compression Tights","تايتس ضغط Nike Pro بقماش Dri-FIT ودعم عضلي فعّال.",650m,180,v4.VendorProfile!,cats[3]){ Brand="Nike",      Sold=74,Thumbnail=ress[47],CreatedAt=DateTime.UtcNow.AddDays(-20) },
//                new("YETI Tundra 45 Cooler","حقيبة تبريد YETI تحافظ على البرودة 5 أيام كاملة.",6500m,20,v4.VendorProfile!,cats[3]){ Brand="YETI",      Sold=7, Thumbnail=ress[48],CreatedAt=DateTime.UtcNow.AddDays(-11) },

//                // ── v5 Nour Books & Beauty ─────────────────────────────
//                new("Atomic Habits - James Clear","الكتاب الأكثر مبيعاً عن بناء عادات إيجابية مترجم للعربية.",180m,600,v5.VendorProfile!,cats[4]){ Brand="Dar Kanz",    Sold=285,Thumbnail=ress[49],CreatedAt=DateTime.UtcNow.AddDays(-65) },
//                new("Think and Grow Rich","كتاب تحفيزي خالد يشرح فلسفة النجاح والثروة عبر 13 مبدأ.",150m,500,v5.VendorProfile!,cats[4]){ Brand="Jarir",       Sold=198,Thumbnail=ress[0],CreatedAt=DateTime.UtcNow.AddDays(-60) },
//                new("Thinking Fast & Slow","رحلة في أعماق العقل البشري مع عالم نوبل دانيال كانيمان.",220m,400,v5.VendorProfile!,cats[4]){ Brand="Dar Shorouk",  Sold=142,Thumbnail=ress[1],CreatedAt=DateTime.UtcNow.AddDays(-55) },
//                new("Kindle Paperwhite 11th Gen","قارئ كتب Kindle بشاشة 6.8 بوصة وبطارية 10 أسابيع.",2500m,80,v5.VendorProfile!,cats[4]){ Brand="Amazon",      Sold=36,Thumbnail=ress[2],CreatedAt=DateTime.UtcNow.AddDays(-30) },
//                new("The Ordinary Skincare Set","مجموعة العناية من The Ordinary: Vitamin C وHyaluronic Acid.",850m,150,v5.VendorProfile!,cats[5]){ Brand="The Ordinary",Sold=76,Thumbnail=ress[3],CreatedAt=DateTime.UtcNow.AddDays(-40) },
//                new("Chanel N°5 EDP 100ml","العطر الأسطوري Chanel رقم 5 بتركيبة كلاسيكية خالدة.",4200m,35,v5.VendorProfile!,cats[5]){ Brand="Chanel",      Sold=21,Thumbnail=ress[4],CreatedAt=DateTime.UtcNow.AddDays(-35) },

//                // ── v9 Mona Beauty ─────────────────────────────────────
//                new("Charlotte Tilbury Magic Cream","كريم الوجه السحري من Charlotte Tilbury 50ml.",1800m,80,v9.VendorProfile!,cats[5]){ Brand="Charlotte Tilbury",Sold=44,Thumbnail=ress[5],CreatedAt=DateTime.UtcNow.AddDays(-45) },
//                new("NARS Orgasm Blush Palette","لوحة خدود NARS بالألوان الكلاسيكية الأيقونية.",950m,100,v9.VendorProfile!,cats[5]){ Brand="NARS",              Sold=58,Thumbnail=ress[6],CreatedAt=DateTime.UtcNow.AddDays(-40) },
//                new("La Mer Moisturizing Cream","كريم La Mer بتركيبة Miracle Broth للترطيب.",3500m,40,v9.VendorProfile!,cats[5]){ Brand="La Mer",             Sold=18,Thumbnail=ress[7],CreatedAt=DateTime.UtcNow.AddDays(-35) },
//                new("Dior Sauvage EDP 100ml","عطر Dior Sauvage بمزيج Bergamot وخشب الصندل.",2800m,60,v9.VendorProfile!,cats[5]){ Brand="Dior",              Sold=35,Thumbnail=ress[8],CreatedAt=DateTime.UtcNow.AddDays(-30) },
//                new("Oral-B iO Series 9","فرشاة أسنان كهربائية بتقنية AI وشاشة ملونة و7 أوضاع.",2200m,60,v9.VendorProfile!,cats[5]){ Brand="Oral-B",            Sold=29,Thumbnail=ress[9],CreatedAt=DateTime.UtcNow.AddDays(-17) },

//                // ── v6 Mostafa Auto & Toys ─────────────────────────────
//                new("LEGO Technic Ferrari 488 GTE","مجموعة LEGO 1677 قطعة لبناء Ferrari 488 GTE.",1800m,40,v6.VendorProfile!,cats[6]){ Brand="LEGO",         Sold=19,Thumbnail=ress[10],CreatedAt=DateTime.UtcNow.AddDays(-42) },
//                new("Ravensburger World Map 1000pc","بازل 1000 قطعة بجودة عالية وتصميم خريطة العالم.",350m,160,v6.VendorProfile!,cats[6]){ Brand="Ravensburger",Sold=62,Thumbnail=ress[11],CreatedAt=DateTime.UtcNow.AddDays(-37) },
//                new("Meguiar's Car Care Kit","مجموعة عناية كاملة بالسيارة من Meguiar's.",650m,210,v6.VendorProfile!,cats[7]){ Brand="Meguiar's",   Sold=88,Thumbnail=ress[12],CreatedAt=DateTime.UtcNow.AddDays(-32) },
//                new("Vantrue N4 3-Channel Dash Cam","كاميرا سيارة ثلاثية القنوات 4K مع رؤية ليلية.",1800m,55,v6.VendorProfile!,cats[7]){ Brand="Vantrue",     Sold=26,Thumbnail=ress[13],CreatedAt=DateTime.UtcNow.AddDays(-27) },
//                new("DEWALT 20V Cordless Drill","حفارة لاسلكية DEWALT 20V مع بطاريتين احتياطيتين.",1200m,75,v6.VendorProfile!,cats[7]){ Brand="DEWALT",     Sold=31,Thumbnail=ress[14],CreatedAt=DateTime.UtcNow.AddDays(-22) },

//                // ── v11 Dina Kids World ─────────────────────────────────
//                new("LEGO City Police Station","مجموعة LEGO City محطة الشرطة 668 قطعة للأطفال.",950m,80,v11.VendorProfile!,cats[6]){ Brand="LEGO",         Sold=37,Thumbnail=ress[15],CreatedAt=DateTime.UtcNow.AddDays(-40) },
//                new("Hot Wheels Ultimate Garage","موقف سيارات Hot Wheels 5 طوابق مع مسارات.",1200m,55,v11.VendorProfile!,cats[6]){ Brand="Hot Wheels",  Sold=24,Thumbnail=ress[16],CreatedAt=DateTime.UtcNow.AddDays(-35) },
//                new("Barbie Dreamhouse 2024","بيت Barbie الحلم بـ3 طوابق و10 غرف وأثاث كامل.",2800m,30,v11.VendorProfile!,cats[6]){ Brand="Barbie",       Sold=18,Thumbnail=ress[17],CreatedAt=DateTime.UtcNow.AddDays(-30) },
//                new("Melissa & Doug Wooden Puzzles","مجموعة بازل خشبية تعليمية للأطفال 2-5 سنوات.",280m,200,v11.VendorProfile!,cats[6]){ Brand="Melissa & Doug",Sold=82,Thumbnail=ress[18],CreatedAt=DateTime.UtcNow.AddDays(-25) },
//                new("LEGO Harry Potter Hogwarts","مجموعة LEGO Harry Potter قلعة هوجوارتس 6020 قطعة.",4500m,15,v11.VendorProfile!,cats[6]){ Brand="LEGO",         Sold=8, Thumbnail=ress[19],CreatedAt=DateTime.UtcNow.AddDays(-2)  },

//                // ── v7 Layla Gaming ────────────────────────────────────
//                new("Xbox Series X 1TB","جهاز Xbox Series X بقوة 12 تيرافلوب وفريم ريت 120fps بجودة 4K.",22000m,20,v7.VendorProfile!,cats[8]){ Brand="Microsoft",  Sold=11,Thumbnail=ress[20],CreatedAt=DateTime.UtcNow.AddDays(-55) },
//                new("Logitech G Pro X Superlight 2","ماوس ألعاب محترف بوزن 60g وسنسور HERO 2 بدقة 32000 DPI.",2200m,60,v7.VendorProfile!,cats[8]){ Brand="Logitech",   Sold=34,Thumbnail=ress[21],CreatedAt=DateTime.UtcNow.AddDays(-50) },
//                new("Corsair K100 RGB Gaming Keyboard","لوحة مفاتيح ألعاب بمفاتيح Cherry MX Speed وإضاءة RGB.",3500m,45,v7.VendorProfile!,cats[8]){ Brand="Corsair",    Sold=22,Thumbnail=ress[22],CreatedAt=DateTime.UtcNow.AddDays(-45) },
//                new("HyperX Cloud Alpha Wireless","سماعات ألعاب لاسلكية بعمر بطارية 300 ساعة.",2800m,50,v7.VendorProfile!,cats[8]){ Brand="HyperX",     Sold=28,Thumbnail=ress[23],CreatedAt=DateTime.UtcNow.AddDays(-40) },
//                new("NVIDIA RTX 4070 Super GPU","بطاقة رسومات NVIDIA بذاكرة 12GB GDDR6X للألعاب 4K.",22000m,10,v7.VendorProfile!,cats[8]){ Brand="NVIDIA",     Sold=5, Thumbnail=ress[24],CreatedAt=DateTime.UtcNow.AddDays(-35) },
//                new("DXRacer Gaming Chair RGB","كرسي ألعاب مريح بدعم قطني وإضاءة RGB.",1800m,35,v7.VendorProfile!,cats[8]){ Brand="DXRacer",    Sold=16,Thumbnail=ress[25],CreatedAt=DateTime.UtcNow.AddDays(-30) },

//                // ── v8 Hassan Smart Home ───────────────────────────────
//                new("Amazon Echo Dot 5th Gen","مكبر صوت ذكي Alexa للتحكم في المنزل الذكي.",1200m,100,v8.VendorProfile!,cats[9]){ Brand="Amazon",     Sold=72,Thumbnail=ress[26],CreatedAt=DateTime.UtcNow.AddDays(-48) },
//                new("Google Nest Thermostat","منظم حرارة ذكي يتعلم جدولك ويوفر الطاقة تلقائياً.",2500m,45,v8.VendorProfile!,cats[9]){ Brand="Google",     Sold=19,Thumbnail=ress[27],CreatedAt=DateTime.UtcNow.AddDays(-43) },
//                new("Ring Video Doorbell Pro 2","جرس باب ذكي بكاميرا 3D Motion Detection.",3200m,35,v8.VendorProfile!,cats[9]){ Brand="Ring",       Sold=14,Thumbnail=ress[28],CreatedAt=DateTime.UtcNow.AddDays(-38) },
//                new("TP-Link Deco XE75 WiFi 6E","راوتر Mesh WiFi 6E بسرعة 7.8 Gbps وتغطية 5000 قدم.",3800m,28,v8.VendorProfile!,cats[9]){ Brand="TP-Link",    Sold=11,Thumbnail=ress[29],CreatedAt=DateTime.UtcNow.AddDays(-33) },
//                new("Aqara Smart Lock U200","قفل باب ذكي ببصمة الإصبع والكود والبطاقة الذكية.",2200m,40,v8.VendorProfile!,cats[9]){ Brand="Aqara",      Sold=8, Thumbnail=ress[30],CreatedAt=DateTime.UtcNow.AddDays(-28) },
//                new("iRobot Roomba j7+ Robot Vacuum","مكنسة روبوت iRobot تتجنب العقبات وتفريغ نفسها تلقائياً.",9500m,20,v8.VendorProfile!,cats[9]){ Brand="iRobot",    Sold=9, Thumbnail=ress[31],CreatedAt=DateTime.UtcNow.AddDays(-23) },
//            };
//            await context.Products.AddRangeAsync(products);
//            await context.SaveChangesAsync();

//            // ── PRODUCT ITEMS & SPECIFICATIONS ──────────────────────────────
//            var piList = new List<ProductItem>
//            {
//                new ProductItem(products[0],"Black Titanium","256GB"), new ProductItem(products[0],"White Titanium","512GB"), new ProductItem(products[0],"Desert Titanium","1TB"),
//                new ProductItem(products[1],"Space Black","1TB SSD"),  new ProductItem(products[1],"Silver","2TB SSD"),
//                new ProductItem(products[2],"Titanium Black","256GB"), new ProductItem(products[2],"Titanium Violet","512GB"),
//                new ProductItem(products[4],"Black","One Size"),       new ProductItem(products[4],"Silver","One Size"),
//                new ProductItem(products[5],"White","One Size"),
//                new ProductItem(products[6],"Blue","64GB"),            new ProductItem(products[6],"Starlight","256GB"),
//                new ProductItem(products[12],"Midnight","41mm"),        new ProductItem(products[12],"Starlight","45mm"), new ProductItem(products[12],"Red","41mm"),
//                new ProductItem(products[18],"White/Black","40"),       new ProductItem(products[18],"Black/Red","42"),   new ProductItem(products[18],"Triple White","44"),
//                new ProductItem(products[19],"Core Black","41"),        new ProductItem(products[19],"Cloud White","43"),
//                new ProductItem(products[20],"White","S"),              new ProductItem(products[20],"White","M"),        new ProductItem(products[20],"White","L"),
//                new ProductItem(products[20],"Black","M"),              new ProductItem(products[20],"Navy","M"),
//                new ProductItem(products[21],"Blue Denim","30"),        new ProductItem(products[21],"Blue Denim","32"),  new ProductItem(products[21],"Dark Denim","34"),
//                new ProductItem(products[22],"501 Blue","32"),          new ProductItem(products[22],"501 Black","32"),
//                new ProductItem(products[23],"Black","M"),              new ProductItem(products[23],"Navy","L"),         new ProductItem(products[23],"Gray","XL"),
//                new ProductItem(products[24],"White","40"),             new ProductItem(products[24],"Black","42"),
//                new ProductItem(products[32],"Charcoal","40oz"),        new ProductItem(products[32],"Cream","40oz"),     new ProductItem(products[32],"Rose Quartz","40oz"),
//                new ProductItem(products[42],"Purple","Standard"),      new ProductItem(products[42],"Teal","Standard"),  new ProductItem(products[42],"Black","Standard"),
//                new ProductItem(products[43],"Blue/White","40"),        new ProductItem(products[43],"Black/Gray","42"),  new ProductItem(products[43],"White/Red","44"),
//                new ProductItem(products[47],"Black","S"),              new ProductItem(products[47],"Black","M"),        new ProductItem(products[47],"Black","L"),
//            };

//            var specs = new List<Specifications>
//            {
//                new Specifications(piList[0], "Screen", "6.7-inch Super Retina XDR"),
//                new Specifications(piList[0], "Processor", "A18 Pro Chip"),
//                new Specifications(piList[0], "RAM", "8GB"),
//                new Specifications(piList[3], "Processor", "Apple M3 Max"),
//                new Specifications(piList[3], "RAM", "48GB Unified Memory"),
//                new Specifications(piList[3], "Storage", "1TB SSD"),
//            };
//            await context.ProductsItems.AddRangeAsync(piList);
//            await context.Specifications.AddRangeAsync(specs);

//            // ── CART ITEMS ─────────────────────────────────────────────────
//            b1.Cart.AddItem(products[0], 1);
//            b1.Cart.AddItem(products[5], 2);
//            b2.Cart.AddItem(products[20], 3);
//            b2.Cart.AddItem(products[21], 1);
//            b3.Cart.AddItem(products[42], 1);
//            b3.Cart.AddItem(products[49], 2);
//            b4.Cart.AddItem(products[60], 1);
//            b5.Cart.AddItem(products[32], 2);

//            // ── WISHLIST ITEMS ─────────────────────────────────────────────
//            b1.Wishlist.Products.Add(products[1]);
//            b1.Wishlist.Products.Add(products[2]);
//            b2.Wishlist.Products.Add(products[18]);
//            b2.Wishlist.Products.Add(products[53]);
//            b3.Wishlist.Products.Add(products[27]);
//            b3.Wishlist.Products.Add(products[71]);
//            b4.Wishlist.Products.Add(products[81]);
//            b4.Wishlist.Products.Add(products[11]);

//            await context.SaveChangesAsync();

//            // ── ORDERS ─────────────────────────────────────────────────────
//            Order CreateOrder(ApplicationUser user, string address, DateTime date, OrderStatus status, bool isPaid, params (int prodIdx, int qty)[] items)
//            {
//                var orderItems = items.Select(i => new OrderItem("temp-id", products[i.prodIdx], i.qty)).ToList();
//                var order = new Order(user.Id, user, orderItems)
//                {
//                    ShippingAddress = address,
//                    CreatedAt = date
//                };

//                foreach (var item in order.orderItems)
//                {
//                    item.OrderId = order.Id;
//                }

//                if (status != OrderStatus.NotActived) order.UpdateStatus(status);
//                if (isPaid) order.MarkAsPaid();

//                return order;
//            }

//            var orders = new List<Order>
//            {
//                CreateOrder(b1, "123 شارع الهرم، الجيزة",     DateTime.UtcNow.AddDays(-25), OrderStatus.Delivered,  true,  (4,1), (20,2)),
//                CreateOrder(b1, "123 شارع الهرم، الجيزة",     DateTime.UtcNow.AddDays(-8),  OrderStatus.Processing, true,  (0,1), (76,1)),
//                CreateOrder(b2, "45 شارع النيل، القاهرة",     DateTime.UtcNow.AddDays(-15), OrderStatus.Shipped,   true,  (21,2), (18,1)),
//                CreateOrder(b2, "45 شارع النيل، القاهرة",     DateTime.UtcNow.AddDays(-2),  OrderStatus.Pending,   false, (3,1)),
//                CreateOrder(b3, "78 شارع الجامعة، المنصورة",  DateTime.UtcNow.AddDays(-10), OrderStatus.Delivered,  true,  (49,3), (42,1)),
//                CreateOrder(b3, "78 شارع الجامعة، المنصورة",  DateTime.UtcNow.AddDays(-1),  OrderStatus.Cancelled, false, (60,1)),
//                CreateOrder(b4, "12 شارع الثورة، الإسكندرية",DateTime.UtcNow.AddDays(-20), OrderStatus.Delivered,  true,  (27,1), (53,2)),
//                CreateOrder(b4, "12 شارع الثورة، الإسكندرية",DateTime.UtcNow.AddDays(-4),  OrderStatus.Processing, true,  (5,1), (12,1)),
//                CreateOrder(b5, "33 شارع الفردوس، طنطا",     DateTime.UtcNow.AddDays(-18), OrderStatus.Delivered,  true,  (50,2), (32,3)),
//                CreateOrder(b5, "33 شارع الفردوس، طنطا",     DateTime.UtcNow.AddDays(-6),  OrderStatus.Shipped,   true,  (1,1), (8,1)),
//            };
//            await context.Orders.AddRangeAsync(orders);
//            await context.SaveChangesAsync();

//            // ── REVIEWS ────────────────────────────────────────────────────
//            var revs = new List<Review>
//            {
//                new Review(products[0], b1, 5, "أفضل هاتف استخدمته! الكاميرا مذهلة وشريحة A18 Pro تجعله أسرع هاتف في السوق.")      { CreatedAt=DateTime.UtcNow.AddDays(-22) },
//                new Review(products[0], b2, 4, "هاتف رائع جداً لكن السعر مرتفع. الكاميرا والتصميم يستحقان التقييم العالي.")         { CreatedAt=DateTime.UtcNow.AddDays(-19) },
//                new Review(products[0], b3, 5, "اشتريته منذ شهر ولا أندم. أداء استثنائي وبطارية تدوم اليوم كاملاً.")                { CreatedAt=DateTime.UtcNow.AddDays(-15) },
//                new Review(products[4], b1, 5, "سماعات رائعة جداً! إلغاء الضوضاء ممتاز وجودة الصوت تفوق التوقعات.")                { CreatedAt=DateTime.UtcNow.AddDays(-30) },
//                new Review(products[4], b4, 5, "أفضل سماعات اشتريتها. البطارية تدوم 30 ساعة والصوت نقي جداً.")                     { CreatedAt=DateTime.UtcNow.AddDays(-25) },
//                new Review(products[5], b2, 5, "AirPods Pro 2 ذات جودة استثنائية. الصوت المحيطي يجعلك في قاعة موسيقى.")            { CreatedAt=DateTime.UtcNow.AddDays(-18) },
//                new Review(products[18], b1, 4, "حذاء مريح جداً للاستخدام اليومي. التصميم عصري والجودة ممتازة.")                     { CreatedAt=DateTime.UtcNow.AddDays(-35) },
//                new Review(products[18], b5, 5, "أفضل حذاء Nike اشتريته في حياتي. الراحة لا تُوصف.")                                 { CreatedAt=DateTime.UtcNow.AddDays(-28) },
//                new Review(products[20], b2, 5, "تيشيرت بجودة خيالية وسعر مناسب. القطن المصري فرق كبير في النعومة.")                { CreatedAt=DateTime.UtcNow.AddDays(-22) },
//                new Review(products[20], b3, 4, "خامة ممتازة وخياطة محكمة. اشتريت 5 قطع وكلها بنفس الجودة.")                         { CreatedAt=DateTime.UtcNow.AddDays(-18) },
//                new Review(products[42], b1, 5, "حصيرة يوغا ذات جودة عالية جداً. مضادة للانزلاق وسهلة التنظيف.")                    { CreatedAt=DateTime.UtcNow.AddDays(-28) },
//                new Review(products[49], b3, 5, "كتاب غيّر حياتي فعلاً! معلومات مبنية على أبحاث علمية ومقدمة ببساطة.")              { CreatedAt=DateTime.UtcNow.AddDays(-45) },
//                new Review(products[49], b4, 5, "من أفضل الكتب التي قرأتها. أنصح به لكل شخص يريد تغيير عاداته.")                    { CreatedAt=DateTime.UtcNow.AddDays(-40) },
//                new Review(products[49], b5, 4, "كتاب ممتاز جداً. قرأته مرتين وفي كل مرة أكتشف شيئاً مفيداً.")                      { CreatedAt=DateTime.UtcNow.AddDays(-35) },
//                new Review(products[27], b2, 4, "ماكينة قهوة ممتازة وسهلة الاستخدام. القهوة تطلع بجودة عالية.")                     { CreatedAt=DateTime.UtcNow.AddDays(-20) },
//                new Review(products[53], b4, 5, "مجموعة رائعة! بشرتي تحسنت بشكل ملحوظ بعد أسبوعين فقط.")                            { CreatedAt=DateTime.UtcNow.AddDays(-15) },
//                new Review(products[60], b3, 5, "LEGO رائع جداً! التجميع ممتع وتفاصيل Ferrari دقيقة جداً.")                           { CreatedAt=DateTime.UtcNow.AddDays(-10) },
//                new Review(products[76], b5, 5, "Alexa ذكية جداً وتتحكم في كل أجهزة المنزل الذكي بسهولة.")                           { CreatedAt=DateTime.UtcNow.AddDays(-8)  },
//                new Review(products[32], b1, 5, "الكوب الأفضل على الإطلاق. يحافظ على البرودة طوال اليوم حتى في الحر الشديد.")        { CreatedAt=DateTime.UtcNow.AddDays(-6)  },
//                new Review(products[32], b2, 5, "اشتريت 3 كوبات للعائلة. الجودة رائعة والألوان جميلة. أفضل كوب جربته.")              { CreatedAt=DateTime.UtcNow.AddDays(-4)  },
//                new Review(products[12], b4, 4, "ساعة Apple رائعة مع تتبع صحي دقيق جداً. أنصح بها لكل مهتم بصحته.")                 { CreatedAt=DateTime.UtcNow.AddDays(-14) },
//                new Review(products[71], b3, 5, "Xbox Series X بقوة هائلة وألعاب بجودة 4K مذهلة. الأفضل في فئته.")                  { CreatedAt=DateTime.UtcNow.AddDays(-48) },
//                new Review(products[78], b5, 4, "Google Nest ذكي جداً ووفّر في فاتورة الكهرباء بشكل ملحوظ.")                          { CreatedAt=DateTime.UtcNow.AddDays(-38) },
//            };

//            // ربط الـ Reviews بالمنتجات مباشرة (أأمن طريقة في EF Core بدل DbContext.Set)
//            void AddReviewsToProduct(int productIndex, params Review[] reviewsToAdd)
//            {
//                if (products[productIndex].Reviews == null)
//                    products[productIndex].Reviews = new List<Review>();

//                foreach (var r in reviewsToAdd)
//                    products[productIndex].Reviews.Add(r);
//            }

//            AddReviewsToProduct(0, revs[0], revs[1], revs[2]); // iPhone
//            AddReviewsToProduct(4, revs[3], revs[4]);           // Sony WH-1000XM5
//            AddReviewsToProduct(5, revs[5]);                     // AirPods Pro 2
//            AddReviewsToProduct(18, revs[6], revs[7]);           // Nike Air Max
//            AddReviewsToProduct(20, revs[8], revs[9]);           // Cotton T-Shirt
//            AddReviewsToProduct(42, revs[10]);                   // Manduka Yoga Mat
//            AddReviewsToProduct(49, revs[11], revs[12], revs[13]); // Atomic Habits
//            AddReviewsToProduct(27, revs[14]);                   // Nespresso
//            AddReviewsToProduct(53, revs[15]);                   // The Ordinary
//            AddReviewsToProduct(60, revs[16]);                   // LEGO Ferrari
//            AddReviewsToProduct(76, revs[17]);                   // Echo Dot
//            AddReviewsToProduct(32, revs[18], revs[19]);         // Stanley Quencher
//            AddReviewsToProduct(12, revs[20]);                   // Apple Watch
//            AddReviewsToProduct(71, revs[21]);                   // Xbox Series X
//            AddReviewsToProduct(78, revs[22]);                   // Google Nest

//            // ── REPLIES ────────────────────────────────────────────────────
//            var replies = new List<ReviewReply>
//            {
//                new ReviewReply(revs[0], b2, "صحيح! الكاميرا خاصةً في الليل مذهلة جداً.")         { CreatedAt=DateTime.UtcNow.AddDays(-21) },
//                new ReviewReply(revs[3], b4, "موافق 100%! أفضل سماعات في السوق دون منازع.")        { CreatedAt=DateTime.UtcNow.AddDays(-29) },
//                new ReviewReply(revs[11],b5, "أنا أيضاً قرأته ومطابق لما قلته تماماً. رائع.")      { CreatedAt=DateTime.UtcNow.AddDays(-44) },
//                new ReviewReply(revs[7], b3, "صح كلامك! اشتريت نفس الحذاء وأنا سعيد جداً.")       { CreatedAt=DateTime.UtcNow.AddDays(-27) },
//                new ReviewReply(revs[18],b3, "نفس التجربة! الكوب معي من ساعة الصبح لآخر الليل.")  { CreatedAt=DateTime.UtcNow.AddDays(-5)  },
//            };

//            revs[0].AddReply(replies[0]);
//            revs[3].AddReply(replies[1]);
//            revs[11].AddReply(replies[2]);
//            revs[7].AddReply(replies[3]);
//            revs[18].AddReply(replies[4]);

//            // ── OFFERS & SUBSCRIBES ────────────────────────────────────────
//            await context.Set<Offer>().AddRangeAsync(new List<Offer>
//            {
//                new Offer(products[0], 15m, DateTime.UtcNow.AddMonths(1), 50),
//                new Offer(products[4], 10m, DateTime.UtcNow.AddDays(15), null),
//                new Offer(products[20], 20m, DateTime.UtcNow.AddMonths(2), 100),
//                new Offer(products[49], 30m, DateTime.UtcNow.AddDays(10), 200),
//                new Offer(products[71], 5m, DateTime.UtcNow.AddMonths(3), null),
//                new Offer(products[32], 10m, DateTime.UtcNow.AddDays(20), 150),
//            });

//            await context.Set<Subscribe>().AddRangeAsync(new List<Subscribe>
//            {
//                new Subscribe(b1.Email!, b1, cats[0]),
//                new Subscribe(b2.Email!, b2, cats[1]),
//                new Subscribe(b3.Email!, b3, cats[4]),
//                new Subscribe(b4.Email!, b4, cats[8]),
//                new Subscribe(b5.Email!, b5, cats[2]),
//            });

//            // SaveChanges الأخير ده هيحفظ (التعليقات + الردود + العروض + الاشتراكات) مع بعض
//            await context.SaveChangesAsync();
//        }
//    }
//}


using eShop.Core.Entities.Categories;
using eShop.Core.Entities.Common;
using eShop.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace eShop.Infrastructure.Persistence.SeedData
{

    public static class FullSeedData
    {
        public static async Task SeedFullDataAsync(
            AppDBContext context,
            UserManager<ApplicationUser> userManager)
        {
            // ══════════════════════════════════════════════
            // GUARD
            // ══════════════════════════════════════════════
            if (await context.categories.AnyAsync()) return;

            // ══════════════════════════════════════════════
            // 1. CATEGORIES
            // ══════════════════════════════════════════════
            var categories = new List<Category>
        {
            new Category ("Electronics", "Phones, Laptops, Accessories and more",   "https://images.unsplash.com/photo-1498049794561-7780e7231661?w=400", "💻" ),
            new Category ("Fashion", "Clothing, Shoes, Bags and Accessories",       "https://images.unsplash.com/photo-1445205170230-053b83016050?w=400", "👗" ),
            new Category ("Home & Kitchen",  "Furniture, Appliances and Home Décor","https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=400", "🏠" ),
            new Category ("Sports", "Gym, Outdoor and Sports Equipment",            "https://images.unsplash.com/photo-1517649763962-0c623066013b?w=400", "⚽" ),
            new Category ("Books",  "Fiction, Non-Fiction, Academic and more",      "https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?w=400", "📚" ),
            new Category ("Beauty", "Skincare, Makeup, Hair Care and Fragrances",   "https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=400", "💄" ),
            new Category ("Gaming", "Consoles, Games, Controllers and Accessories", "https://images.unsplash.com/photo-1612287230202-1ff1d85d1bdf?w=400", "🎮" ),
        };

            await context.categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            // ══════════════════════════════════════════════
            // 2. RESOURCES
            // Row order matters — بعد الـ insert هترجعلي الـ IDs
            // بالترتيب ده:
            //   [0–14]   Thumbnails: Electronics  (products 1–15)
            //   [15–24]  Thumbnails: Fashion       (products 16–25)
            //   [25–34]  Thumbnails: Home&Kitchen  (products 26–35)
            //   [35–44]  Thumbnails: Sports        (products 36–45)
            //   [45–54]  Thumbnails: Books         (products 46–55)
            //   [55–64]  Thumbnails: Beauty        (products 56–65)
            //   [65–74]  Thumbnails: Gaming        (products 66–75)
            //   [75–99]  Thumbnails: Extra         (products 76–100)
            //   [100–129] ProductItem images       (30 images)
            //   [130–134] Videos IsImage=false     (5 videos)
            // ══════════════════════════════════════════════
            var resources = new List<Resources>
        {
            // ── Electronics thumbnails [0–14] ─────────────────────────────────
            new Resources("https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=600", true),  // 0
            new Resources("https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=600", true),  // 1
            new Resources("https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=600", true),  // 2
            new Resources("https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=600", true),  // 3
            new Resources("https://images.unsplash.com/photo-1574944985070-8f3ebc6b79d2?w=600", true),  // 4
            new Resources("https://images.unsplash.com/photo-1585771724684-38269d6639fd?w=600", true),  // 5
            new Resources("https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=600", true),  // 6
            new Resources("https://images.unsplash.com/photo-1491553895911-0055eca6402d?w=600", true),  // 7
            new Resources("https://images.unsplash.com/photo-1542496658-e33a6d0d655f?w=600", true),     // 8
            new Resources("https://images.unsplash.com/photo-1526406915894-7bcd65f60845?w=600", true),  // 9
            new Resources("https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=600", true),  // 10
            new Resources("https://images.unsplash.com/photo-1548036328-c9fa89d128fa?w=600", true),     // 11
            new Resources("https://images.unsplash.com/photo-1484704849700-f032a568e944?w=600", true),  // 12
            new Resources("https://images.unsplash.com/photo-1546435770-a3e426bf472b?w=600", true),     // 13
            new Resources("https://images.unsplash.com/photo-1512054502232-10a0a035d672?w=600", true),  // 14
            // ── Fashion thumbnails [15–24] ────────────────────────────────────
            new Resources("https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=600", true),  // 15
            new Resources("https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=600", true),     // 16
            new Resources("https://images.unsplash.com/photo-1434389677669-e08b4cac3105?w=600", true),  // 17
            new Resources("https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=600", true),     // 18
            new Resources("https://images.unsplash.com/photo-1591047139829-d91aecb6caea?w=600", true),  // 19
            new Resources("https://images.unsplash.com/photo-1576995853123-5a10305d93c0?w=600", true),  // 20
            new Resources("https://images.unsplash.com/photo-1460353581641-37baddab0fa2?w=600", true),  // 21
            new Resources("https://images.unsplash.com/photo-1600185365483-26d7a4cc7519?w=600", true),  // 22
            new Resources("https://images.unsplash.com/photo-1490481651871-ab68de25d43d?w=600", true),  // 23
            new Resources("https://images.unsplash.com/photo-1471478331149-c72f17e33c73?w=600", true),  // 24
            // ── Home & Kitchen thumbnails [25–34] ─────────────────────────────
            new Resources("https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=600", true),     // 25
            new Resources("https://images.unsplash.com/photo-1484154218962-a197022b5858?w=600", true),  // 26
            new Resources("https://images.unsplash.com/photo-1615873968403-89e068629265?w=600", true),  // 27
            new Resources("https://images.unsplash.com/photo-1586208958839-06c17cacdf08?w=600", true),  // 28
            new Resources("https://images.unsplash.com/photo-1556909172-54557c7e4fb7?w=600", true),     // 29
            new Resources("https://images.unsplash.com/photo-1567538096630-e0c55bd6374c?w=600", true),  // 30
            new Resources("https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=600", true),  // 31
            new Resources("https://images.unsplash.com/photo-1502741338009-cac2772e18bc?w=600", true),  // 32
            new Resources("https://images.unsplash.com/photo-1615486511484-92e172cc4d0b?w=600", true),  // 33
            new Resources("https://images.unsplash.com/photo-1526170375885-4d8ecf77b99f?w=600", true),  // 34
            // ── Sports thumbnails [35–44] ─────────────────────────────────────
            new Resources("https://images.unsplash.com/photo-1517649763962-0c623066013b?w=600", true),  // 35
            new Resources("https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?w=600", true),  // 36
            new Resources("https://images.unsplash.com/photo-1556741533-6e6a62bd8b49?w=600", true),     // 37
            new Resources("https://images.unsplash.com/photo-1539794830467-1f1755804d13?w=600", true),  // 38
            new Resources("https://images.unsplash.com/photo-1576678927484-cc907957088c?w=600", true),  // 39
            new Resources("https://images.unsplash.com/photo-1562771242-a02d9090c90c?w=600", true),     // 40
            new Resources("https://images.unsplash.com/photo-1518611012118-696072aa579a?w=600", true),  // 41
            new Resources("https://images.unsplash.com/photo-1549476464-37392f717541?w=600", true),     // 42
            new Resources("https://images.unsplash.com/photo-1553545204-4f7d339aa06a?w=600", true),     // 43
            new Resources("https://images.unsplash.com/photo-1508235490000-49cd74773e6e?w=600", true),  // 44
            // ── Books thumbnails [45–54] ──────────────────────────────────────
            new Resources("https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?w=600", true),  // 45
            new Resources("https://images.unsplash.com/photo-1512820790803-83ca734da794?w=600", true),  // 46
            new Resources("https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=600", true),  // 47
            new Resources("https://images.unsplash.com/photo-1543002588-bfa74002ed7e?w=600", true),     // 48
            new Resources("https://images.unsplash.com/photo-1535398089889-dd807df1dfaa?w=600", true),  // 49
            new Resources("https://images.unsplash.com/photo-1553729459-efe14ef6055d?w=600", true),     // 50
            new Resources("https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=600", true),     // 51
            new Resources("https://images.unsplash.com/photo-1589998059171-988d887df646?w=600", true),  // 52
            new Resources("https://images.unsplash.com/photo-1516979187457-637abb4f9353?w=600", true),  // 53
            new Resources("https://images.unsplash.com/photo-1497633762265-9d179a990aa6?w=600", true),  // 54
            // ── Beauty thumbnails [55–64] ─────────────────────────────────────
            new Resources("https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=600", true),  // 55
            new Resources("https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=600", true),  // 56
            new Resources("https://images.unsplash.com/photo-1620916566398-39f1143ab7be?w=600", true),  // 57
            new Resources("https://images.unsplash.com/photo-1583241800699-73a3581b09b7?w=600", true),  // 58
            new Resources("https://images.unsplash.com/photo-1608248543803-ba4f8c70ae0b?w=600", true),  // 59
            new Resources("https://images.unsplash.com/photo-1571781926291-c477ebfd024b?w=600", true),  // 60
            new Resources("https://images.unsplash.com/photo-1599305090598-fe179d501227?w=600", true),  // 61
            new Resources("https://images.unsplash.com/photo-1631730486572-226d1f595b68?w=600", true),  // 62
            new Resources("https://images.unsplash.com/photo-1512207736890-6ffed8a84e8d?w=600", true),  // 63
            new Resources("https://images.unsplash.com/photo-1617897903246-719242758050?w=600", true),  // 64
            // ── Gaming thumbnails [65–74] ─────────────────────────────────────
            new Resources("https://images.unsplash.com/photo-1612287230202-1ff1d85d1bdf?w=600", true),  // 65
            new Resources("https://images.unsplash.com/photo-1585620385456-4759f9b5c7d9?w=600", true),  // 66
            new Resources("https://images.unsplash.com/photo-1493711662062-fa541adb3fc8?w=600", true),  // 67
            new Resources("https://images.unsplash.com/photo-1550745165-9bc0b252726f?w=600", true),     // 68
            new Resources("https://images.unsplash.com/photo-1526509867162-5b0c0d1b4b33?w=600", true),  // 69
            new Resources("https://images.unsplash.com/photo-1560253023-3ec5d502959f?w=600", true),     // 70
            new Resources("https://images.unsplash.com/photo-1598550476439-6847785fcea6?w=600", true),  // 71
            new Resources("https://images.unsplash.com/photo-1607853202273-797f1c22a38e?w=600", true),  // 72
            new Resources("https://images.unsplash.com/photo-1538481199705-c710c4e965fc?w=600", true),  // 73
            new Resources("https://images.unsplash.com/photo-1621259182978-fbf93132d53d?w=600", true),  // 74
            // ── Extra thumbnails [75–99] ──────────────────────────────────────
            new Resources("https://images.unsplash.com/photo-1519389950473-47ba0277781c?w=600", true),  // 75
            new Resources("https://images.unsplash.com/photo-1555041469-a586c61ea9bc?w=600", true),     // 76
            new Resources("https://images.unsplash.com/photo-1587202372775-e229f172b9d7?w=600", true),  // 77
            new Resources("https://images.unsplash.com/photo-1559056199-641a0ac8b55e?w=600", true),     // 78
            new Resources("https://images.unsplash.com/photo-1513519245088-0e12902e35ca?w=600", true),  // 79
            new Resources("https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=600", true),  // 80
            new Resources("https://images.unsplash.com/photo-1605902711622-cfb43c4437b5?w=600", true),  // 81
            new Resources("https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=600", true),  // 82
            new Resources("https://images.unsplash.com/photo-1593640408182-31c228fddf70?w=600", true),  // 83
            new Resources("https://images.unsplash.com/photo-1525966222134-fcfa99b8ae77?w=600", true),  // 84
            new Resources("https://images.unsplash.com/photo-1579586337278-3befd40fd17a?w=600", true),  // 85
            new Resources("https://images.unsplash.com/photo-1516914943479-89db7d9ae7f2?w=600", true),  // 86
            new Resources("https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=600", true),  // 87
            new Resources("https://images.unsplash.com/photo-1623998021451-27c2bf25e41e?w=600", true),  // 88
            new Resources("https://images.unsplash.com/photo-1473496169904-658ba7574b0d?w=600", true),  // 89
            new Resources("https://images.unsplash.com/photo-1590502160462-58b41354f588?w=600", true),  // 90
            new Resources("https://images.unsplash.com/photo-1604335399105-a0c585fd81a1?w=600", true),  // 91
            new Resources("https://images.unsplash.com/photo-1551488831-00ddcb6c6bd3?w=600", true),     // 92
            new Resources("https://images.unsplash.com/photo-1602143407151-7111542de6e8?w=600", true),  // 93
            new Resources("https://images.unsplash.com/photo-1558980664-3a031cf67ea8?w=600", true),     // 94
            new Resources("https://images.unsplash.com/photo-1574944985070-8f3ebc6b79d2?w=600", true),  // 95
            new Resources("https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=600", true),  // 96
            new Resources("https://images.unsplash.com/photo-1512054502232-10a0a035d672?w=600", true),  // 97
            new Resources("https://images.unsplash.com/photo-1548036328-c9fa89d128fa?w=600", true),     // 98
            new Resources("https://images.unsplash.com/photo-1484704849700-f032a568e944?w=600", true),  // 99

            // ── ProductItem extra images [100–129] ────────────────────────────
            new Resources("https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=800", true),  // 100
            new Resources("https://images.unsplash.com/photo-1565849904461-04a58ad377e0?w=800", true),  // 101
            new Resources("https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=800", true),  // 102
            new Resources("https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=800", true),  // 103
            new Resources("https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800", true),  // 104
            new Resources("https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=800", true),     // 105
            new Resources("https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=800", true),  // 106
            new Resources("https://images.unsplash.com/photo-1434389677669-e08b4cac3105?w=800", true),  // 107
            new Resources("https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=800", true),     // 108
            new Resources("https://images.unsplash.com/photo-1484154218962-a197022b5858?w=800", true),  // 109
            new Resources("https://images.unsplash.com/photo-1517649763962-0c623066013b?w=800", true),  // 110
            new Resources("https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?w=800", true),  // 111
            new Resources("https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?w=800", true),  // 112
            new Resources("https://images.unsplash.com/photo-1512820790803-83ca734da794?w=800", true),  // 113
            new Resources("https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=800", true),  // 114
            new Resources("https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=800", true),  // 115
            new Resources("https://images.unsplash.com/photo-1612287230202-1ff1d85d1bdf?w=800", true),  // 116
            new Resources("https://images.unsplash.com/photo-1585620385456-4759f9b5c7d9?w=800", true),  // 117
            new Resources("https://images.unsplash.com/photo-1493711662062-fa541adb3fc8?w=800", true),  // 118
            new Resources("https://images.unsplash.com/photo-1550745165-9bc0b252726f?w=800", true),     // 119
            new Resources("https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800", true),     // 120
            new Resources("https://images.unsplash.com/photo-1591047139829-d91aecb6caea?w=800", true),  // 121
            new Resources("https://images.unsplash.com/photo-1576995853123-5a10305d93c0?w=800", true),  // 122
            new Resources("https://images.unsplash.com/photo-1460353581641-37baddab0fa2?w=800", true),  // 123
            new Resources("https://images.unsplash.com/photo-1607853202273-797f1c22a38e?w=800", true),  // 124
            new Resources("https://images.unsplash.com/photo-1538481199705-c710c4e965fc?w=800", true),  // 125
            new Resources("https://images.unsplash.com/photo-1560253023-3ec5d502959f?w=800", true),     // 126
            new Resources("https://images.unsplash.com/photo-1526509867162-5b0c0d1b4b33?w=800", true),  // 127
            new Resources("https://images.unsplash.com/photo-1598550476439-6847785fcea6?w=800", true),  // 128
            new Resources("https://images.unsplash.com/photo-1621259182978-fbf93132d53d?w=800", true),  // 129

            // ── Videos IsImage=false [130–134] ────────────────────────────────
            new Resources("https://www.pexels.com/video/7234345/", false),  // 130
            new Resources("https://www.pexels.com/video/4065976/", false),  // 131
            new Resources("https://www.pexels.com/video/3252203/", false),  // 132
            new Resources("https://www.pexels.com/video/6007455/", false),  // 133
            new Resources("https://www.pexels.com/video/5527845/", false),  // 134
        };

            await context.Resources.AddRangeAsync(resources);
            await context.SaveChangesAsync();

            // ══════════════════════════════════════════════
            // 3. USERS (10 Vendors + 10 Buyers)
            // ══════════════════════════════════════════════
            async Task CreateUser(string email, string fullName, string role)
            {
                if (await userManager.FindByEmailAsync(email) is not null) return;
                var user = new ApplicationUser(email, fullName);
                var result = await userManager.CreateAsync(user, "Test@1234");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, role);
            }

            // Vendors
            await CreateUser("vendor1@swiftcart.com", "Ahmed Hassan", "Vender");
            await CreateUser("vendor2@swiftcart.com", "Mohamed Ali", "Vender");
            await CreateUser("vendor3@swiftcart.com", "Khaled Ibrahim", "Vender");
            await CreateUser("vendor4@swiftcart.com", "Omar Youssef", "Vender");
            await CreateUser("vendor5@swiftcart.com", "Amr Mahmoud", "Vender");
            await CreateUser("vendor6@swiftcart.com", "Tarek Nasser", "Vender");
            await CreateUser("vendor7@swiftcart.com", "Hossam Samir", "Vender");
            await CreateUser("vendor8@swiftcart.com", "Youssef Adel", "Vender");
            await CreateUser("vendor9@swiftcart.com", "Sherif Fawzy", "Vender");
            await CreateUser("vendor10@swiftcart.com", "Karim Mostafa", "Vender");

            // Buyers
            await CreateUser("buyer1@swiftcart.com", "Sara Ahmed", "User");
            await CreateUser("buyer2@swiftcart.com", "Nour Mohamed", "User");
            await CreateUser("buyer3@swiftcart.com", "Mona Hassan", "User");
            await CreateUser("buyer4@swiftcart.com", "Rana Khalil", "User");
            await CreateUser("buyer5@swiftcart.com", "Dina Youssef", "User");
            await CreateUser("buyer6@swiftcart.com", "Heba Ibrahim", "User");
            await CreateUser("buyer7@swiftcart.com", "Yasmine Omar", "User");
            await CreateUser("buyer8@swiftcart.com", "Reem Tarek", "User");
            await CreateUser("buyer9@swiftcart.com", "Laila Sherif", "User");
            await CreateUser("buyer10@swiftcart.com", "Mariam Karim", "User");
        }
    }
}