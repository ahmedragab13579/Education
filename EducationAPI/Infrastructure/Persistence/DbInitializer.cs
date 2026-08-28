using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            string[] roles = { "Student", "Admin" };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new ApplicationRole(roleName));
                }
            }
        }

        public static async Task SeedCoursesAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (await context.Set<Course>().AnyAsync())
            {
                return;
            }

            var courses = new List<Course>
            {
                CreateCourse(
                    "مقدمة في الذكاء الاصطناعي وتعلم الآلة",
                    "دورة شاملة ومبسطة للتعرف على المفاهيم الأساسية للذكاء الاصطناعي وخوارزميات تعلم الآلة وتطبيقاتها العملية في مختلف المجالات.",
                    49.99m,
                    "Hashim EduTech",
                    "/images/courses/course-01-ai-intro.jpeg",
                    4.8
                ),
                CreateCourse(
                    "تعلم الآلة باستخدام Python وScikit-learn",
                    "تعلم كيفية بناء وتدريب وتقييم نماذج تعلم الآلة المتطورة باستخدام لغة بايثون ومكتبة Scikit-learn الشهيرة وتطبيقاتها الواقعية.",
                    59.99m,
                    "Farisology",
                    "/images/courses/course-02-python-ml.jpeg",
                    4.8
                ),
                CreateCourse(
                    "الشبكات العصبية الاصطناعية من الصفر",
                    "شرح عميق ومفصل لأساسيات الشبكات العصبية الاصطناعية، دالات التنشيط، خوارزميات الانتشار الخلفي والتحسين الرياضي للنماذج.",
                    69.99m,
                    "Hesham Asem",
                    "/images/courses/course-03-neural-networks.jpeg",
                    4.8
                ),
                CreateCourse(
                    "Deep Learning والشبكات العصبية باستخدام Python",
                    "احتراف التعلم العميق والشبكات العصبية الالتفافية والمعاودة باستخدام مكتبات بايثون المتقدمة وبناء حلول ذكية حديثة.",
                    79.99m,
                    "Codezilla",
                    "/images/courses/course-04-deep-learning.jpeg",
                    4.8
                ),
                CreateCourse(
                    "Computer Vision ومعالجة الصور باستخدام Python",
                    "تطبيقات الرؤية الحاسوبية ومعالجة الصور الرقمية، التعرف على الوجوه والأجسام وتتبع الحركة باستخدام OpenCV وبايثون.",
                    89.99m,
                    "Codezilla",
                    "/images/courses/course-05-computer-vision.jpeg",
                    4.9
                ),
                CreateCourse(
                    "معالجة اللغة الطبيعية NLP باستخدام Python",
                    "تقنيات معالجة اللغات الطبيعية وتحليل النصوص واستخراج المشاعر وبناء روبوتات الدردشة الذكية ونماذج التضمين اللغوي.",
                    74.99m,
                    "Hesham Asem",
                    "/images/courses/course-06-nlp.jpeg",
                    4.8
                ),
                CreateCourse(
                    "مشروع Machine Learning كامل من تحليل البيانات إلى تطبيق ويب",
                    "مشروع عملي متكامل لبناء نموذج تعلم آلة ونشره كتطبيق ويب تفاعلي وجاهز للإنتاج والاستخدام الفعلي خطوة بخطوة.",
                    99.99m,
                    "Zeyad Ahmed",
                    "/images/courses/course-07-ml-project.jpeg",
                    4.9
                ),
                CreateCourse(
                    "مدخل إلى تحليل البيانات من الصفر",
                    "المفاهيم التأسيسية لتحليل البيانات، دورة حياة البيانات، جمع وتنظيف وتلخيص واستخراج الرؤى القيمة لدعم اتخاذ القرارات.",
                    39.99m,
                    "Khaled Shaaban",
                    "/images/courses/course-08-data-intro.jpeg",
                    5.0
                ),
                CreateCourse(
                    "Excel لتحليل البيانات من الصفر إلى الاحتراف",
                    "إتقان مايكروسوفت إكسيل لتحليل البيانات، الجداول المحورية Pivot Tables، الدوال المتقدمة، وبناء لوحات المتابعة التفاعلية.",
                    44.99m,
                    "Khaled Shaaban",
                    "/images/courses/course-09-excel.jpeg",
                    5.0
                ),
                CreateCourse(
                    "SQL وتحليل قواعد البيانات",
                    "تعلم لغة SQL لاسترجاع وتحليل البيانات من قواعد البيانات العلائقية، كتابة استعلامات معقدة وتحسين كفاءة التقارير.",
                    54.99m,
                    "Mohamed El Desouki",
                    "/images/courses/course-10-sql.jpeg",
                    5.0
                ),
                CreateCourse(
                    "Power BI من الصفر إلى بناء Dashboards احترافية",
                    "تصميم تقارير ولوحات معلومات تفاعلية واحترافية باستخدام Microsoft Power BI ومشاركة التحليلات مع فرق العمل والمؤسسات.",
                    64.99m,
                    "Mahmoud Sammour",
                    "/images/courses/course-11-powerbi.jpeg",
                    5.0
                ),
                CreateCourse(
                    "Python لتحليل البيانات باستخدام NumPy وPandas وMatplotlib",
                    "استخدام بايثون كأداة قوية في علم وتحليل البيانات مع المكتبات الأساسية NumPy وPandas وتصور البيانات عبر Matplotlib وSeaborn.",
                    69.99m,
                    "Ons أنس",
                    "/images/courses/course-12-python-data.jpeg",
                    5.0
                ),
                CreateCourse(
                    "مشروع تحليل بيانات متكامل",
                    "تطبيق عملي واقعي على مجموعة بيانات ضخمة من مرحلة الاستكشاف والتنظيف وحتى إعداد التقرير النهائي وعرض النتائج بدقة.",
                    84.99m,
                    "Mustafa Othman",
                    "/images/courses/course-13-data-project.jpeg",
                    5.0
                )
            };

            context.Set<Course>().AddRange(courses);
            await context.SaveChangesAsync();
        }

        public static async Task SeedUsersAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var usersToSeed = new[]
            {
                (FirstName: "Ahmed", LastName: "Admin", Email: "admin@education.com", Role: "Admin"),
                (FirstName: "Sara", LastName: "Hassan", Email: "sara.hassan@education.com", Role: "Student"),
                (FirstName: "Mohamed", LastName: "Ali", Email: "mohamed.ali@education.com", Role: "Student"),
                (FirstName: "Fatima", LastName: "Khaled", Email: "fatima.khaled@education.com", Role: "Student"),
                (FirstName: "Omar", LastName: "Ibrahim", Email: "omar.ibrahim@education.com", Role: "Student")
            };

            const string defaultPassword = "Test@1234567";

            foreach (var userDef in usersToSeed)
            {
                var existingUser = await userManager.FindByEmailAsync(userDef.Email);
                if (existingUser == null)
                {
                    var user = new ApplicationUser(userDef.FirstName, userDef.LastName, userDef.Email, userDef.Email);
                    user.EmailConfirmed = true;

                    var createResult = await userManager.CreateAsync(user, defaultPassword);
                    if (createResult.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, userDef.Role);
                    }
                }
            }
        }

        private static Course CreateCourse(string title, string description, decimal price, string instructorName, string imageUrl, double rating)
        {
            var course = new Course(title, description, price, instructorName, imageUrl);
            course.UpdateRating(rating);
            return course;
        }
    }
}
