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
                // الذكاء الاصطناعي وتعلم الآلة
                CreateCourse(
                    "مقدمة في الذكاء الاصطناعي وتعلم الآلة",
                    "دورة شاملة ومبسطة للتعرف على المفاهيم الأساسية للذكاء الاصطناعي وخوارزميات تعلم الآلة وتطبيقاتها العملية في مختلف المجالات.",
                    49.99m,
                    "Hashim EduTech",
                    "الذكاء الاصطناعي وتعلم الآلة",
                    "https://www.youtube.com/watch?v=sZ7hwc9ip3E",
                    "/images/courses/course-01-ai-intro.jpeg",
                    4.8
                ),
                CreateCourse(
                    "تعلم الآلة باستخدام Python وScikit-learn",
                    "تعلم كيفية بناء وتدريب وتقييم نماذج تعلم الآلة المتطورة باستخدام لغة بايثون ومكتبة Scikit-learn الشهيرة وتطبيقاتها الواقعية.",
                    59.99m,
                    "Farisology",
                    "الذكاء الاصطناعي وتعلم الآلة",
                    "https://www.youtube.com/@Farisology",
                    "/images/courses/course-02-python-ml.jpeg",
                    4.8
                ),
                CreateCourse(
                    "الشبكات العصبية الاصطناعية من الصفر",
                    "شرح عميق ومفصل لأساسيات الشبكات العصبية الاصطناعية، دالات التنشيط، خوارزميات الانتشار الخلفي والتحسين الرياضي للنماذج.",
                    69.99m,
                    "Hesham Asem",
                    "الذكاء الاصطناعي وتعلم الآلة",
                    "https://youtube.com/playlist?list=PL6-3IRz2XF5UX-Yi32r925nsgW-3GrnSa&si=Fy_tF6CCQWLF2J3z",
                    "/images/courses/course-03-neural-networks.jpeg",
                    4.8
                ),
                CreateCourse(
                    "Deep Learning والشبكات العصبية باستخدام Python",
                    "احتراف التعلم العميق والشبكات العصبية الالتفافية والمعاودة باستخدام مكتبات بايثون المتقدمة وبناء حلول ذكية حديثة.",
                    79.99m,
                    "Codezilla",
                    "الذكاء الاصطناعي وتعلم الآلة",
                    "https://www.youtube.com/@Codezilla",
                    "/images/courses/course-04-deep-learning.jpeg",
                    4.8
                ),
                CreateCourse(
                    "Computer Vision ومعالجة الصور باستخدام Python",
                    "تطبيقات الرؤية الحاسوبية ومعالجة الصور الرقمية، التعرف على الوجوه والأجسام وتتبع الحركة باستخدام OpenCV وبايثون.",
                    89.99m,
                    "Codezilla",
                    "الذكاء الاصطناعي وتعلم الآلة",
                    "https://www.youtube.com/@Codezilla",
                    "/images/courses/course-05-computer-vision.jpeg",
                    4.9
                ),
                CreateCourse(
                    "معالجة اللغة الطبيعية NLP باستخدام Python",
                    "تقنيات معالجة اللغات الطبيعية وتحليل النصوص واستخراج المشاعر وبناء روبوتات الدردشة الذكية ونماذج التضمين اللغوي.",
                    74.99m,
                    "Hesham Asem",
                    "الذكاء الاصطناعي وتعلم الآلة",
                    "https://youtube.com/playlist?list=PL6-3IRz2XF5XpTaCGcWlSx-hy8JcIxsU7&si=sZY_VM384K-fTrZo",
                    "/images/courses/course-06-nlp.jpeg",
                    4.8
                ),
                CreateCourse(
                    "مشروع Machine Learning كامل من تحليل البيانات إلى تطبيق ويب",
                    "مشروع عملي متكامل لبناء نموذج تعلم آلة ونشره كتطبيق ويب تفاعلي وجاهز للإنتاج والاستخدام الفعلي خطوة بخطوة.",
                    99.99m,
                    "Zeyad Ahmed",
                    "الذكاء الاصطناعي وتعلم الآلة",
                    "https://www.youtube.com/watch?v=rEPtALuij90",
                    "/images/courses/course-07-ml-project.jpeg",
                    4.9
                ),

                // تحليل البيانات وعلوم البيانات
                CreateCourse(
                    "مدخل إلى تحليل البيانات من الصفر",
                    "المفاهيم التأسيسية لتحليل البيانات، دورة حياة البيانات، جمع وتنظيف وتلخيص واستخراج الرؤى القيمة لدعم اتخاذ القرارات.",
                    39.99m,
                    "Khaled Shaaban",
                    "تحليل البيانات وعلوم البيانات",
                    "https://youtube.com/playlist?list=PLX7gALGQvxQPMVb2eTW4jid8YakbrFmaz&si=W4LAsucMVxocmu2Q",
                    "/images/courses/course-08-data-intro.jpeg",
                    5.0
                ),
                CreateCourse(
                    "Excel لتحليل البيانات من الصفر إلى الاحتراف",
                    "إتقان مايكروسوفت إكسيل لتحليل البيانات، الجداول المحورية Pivot Tables، الدوال المتقدمة، وبناء لوحات المتابعة التفاعلية.",
                    44.99m,
                    "Khaled Shaaban",
                    "تحليل البيانات وعلوم البيانات",
                    "https://youtube.com/playlist?list=PLX7gALGQvxQPMVb2eTW4jid8YakbrFmaz&si=W4LAsucMVxocmu2Q",
                    "/images/courses/course-09-excel.jpeg",
                    5.0
                ),
                CreateCourse(
                    "SQL وتحليل قواعد البيانات",
                    "تعلم لغة SQL لاسترجاع وتحليل البيانات من قواعد البيانات العلائقية، كتابة استعلامات معقدة وتحسين كفاءة التقارير.",
                    54.99m,
                    "Mohamed El Desouki",
                    "تحليل البيانات وعلوم البيانات",
                    "https://youtu.be/-_wLgK0IKfo?si=tsdoEwi55tDMxp4u",
                    "/images/courses/course-10-sql.jpeg",
                    5.0
                ),
                CreateCourse(
                    "Power BI من الصفر إلى بناء Dashboards احترافية",
                    "تصميم تقارير ولوحات معلومات تفاعلية واحترافية باستخدام Microsoft Power BI ومشاركة التحليلات مع فرق العمل والمؤسسات.",
                    64.99m,
                    "Mahmoud Sammour",
                    "تحليل البيانات وعلوم البيانات",
                    "https://www.youtube.com/watch?v=lCyypc8IHLo&utm_source=chatgpt.com",
                    "/images/courses/course-11-powerbi.jpeg",
                    5.0
                ),
                CreateCourse(
                    "Python لتحليل البيانات باستخدام NumPy وPandas وMatplotlib",
                    "استخدام بايثون كأداة قوية في علم وتحليل البيانات مع المكتبات الأساسية NumPy وPandas وتصور البيانات عبر Matplotlib وSeaborn.",
                    69.99m,
                    "Ons أنس",
                    "تحليل البيانات وعلوم البيانات",
                    "https://youtube.com/@inesriahi?si=wMzShPrsceQV-yRd",
                    "/images/courses/course-12-python-data.jpeg",
                    5.0
                ),
                CreateCourse(
                    "مشروع تحليل بيانات متكامل",
                    "تطبيق عملي واقعي على مجموعة بيانات ضخمة من مرحلة الاستكشاف والتنظيف وحتى إعداد التقرير النهائي وعرض النتائج بدقة.",
                    84.99m,
                    "Mustafa Othman",
                    "تحليل البيانات وعلوم البيانات",
                    "https://youtu.be/NuwFR2f1aVE?si=Y1McAWknGJM2thCp",
                    "/images/courses/course-13-data-project.jpeg",
                    5.0
                ),

                // الجرافيك
                CreateCourse(
                    "دورة القواعد الأكاديمية للتصميم",
                    "دورة تأسيسية لفهم قواعد ومبادئ التصميم الجرافيكي، وتساعد المبتدئ على فهم التكوين والألوان والخطوط والعناصر البصرية قبل التعمق في استخدام برامج التصميم.",
                    49.99m,
                    "Nour Homsi",
                    "الجرافيك",
                    "https://youtube.com/playlist?list=PLPTNqXpQ2tbgmAshpoR02QO4BfyWX3Dzs&si=HCNTbwyvCaEuvmRO",
                    "/images/courses/course-14-graphic-rules.jpeg",
                    5.0
                ),
                CreateCourse(
                    "دورة تعلم Photoshop من الصفر",
                    "دورة متدرجة لتعلم Photoshop من الأساسيات، وتشمل التعرف على واجهة البرنامج وأدواته والطبقات والتحديد والألوان ومعالجة الصور وتنفيذ التصميمات المختلفة بشكل عملي.",
                    59.99m,
                    "mostafa makram TV",
                    "الجرافيك",
                    "https://youtube.com/playlist?list=PLZ5zEGbaMXXWsB4rL674dSs3K4B_95pOk&si=Gso0-0I4W6sCG6wC",
                    "/images/courses/course-15-photoshop.jpeg",
                    5.0
                ),
                CreateCourse(
                    "دورة تصميمات السوشيال ميديا",
                    "دورة تطبيقية تركز على تصميم محتوى السوشيال ميديا، وتساعد المتعلم على تحويل الأفكار والمحتوى إلى تصميمات جذابة مناسبة للمنصات المختلفة، مع التركيز على التطبيق العملي.",
                    64.99m,
                    "Mohamed Ali",
                    "الجرافيك",
                    "https://youtube.com/playlist?list=PLbHk5KPrf7yOVtXREdyfabvDnHYaNtv0B&si=foLPzuSyWvqKyJmy",
                    "/images/courses/course-16-social-media.jpeg",
                    5.0
                ),
                CreateCourse(
                    "دورة Adobe Illustrator من الصفر",
                    "دورة متكاملة لتعلم Adobe Illustrator، تبدأ من التعرف على البرنامج وواجهته وأدواته، ثم التعامل مع الأشكال والألوان والـArtboards والطبقات وأدوات الرسم، وتنتقل إلى تطبيقات عملية في التصميم والرسومات والشعارات.",
                    69.99m,
                    "محمد خيال",
                    "الجرافيك",
                    "https://youtube.com/playlist?list=PLHoKeP3s3W92HTLX_mJeha4SnGdZ9E2VQ&si=NiF_R3nTyJ_U9pzD",
                    "/images/courses/course-17-illustrator.jpeg",
                    5.0
                ),
                CreateCourse(
                    "دورة التصميم التجاري والإعلاني",
                    "دورة متخصصة في التصميم التجاري والإعلاني، تركز على بناء تصميمات تخدم أهدافًا تسويقية وإعلانية، وتتناول طريقة التعامل مع فكرة الإعلان وتكوين التصميم والعناصر البصرية وإخراج العمل بصورة احترافية.",
                    74.99m,
                    "محمد خيال",
                    "الجرافيك",
                    "https://youtube.com/playlist?list=PLHoKeP30rKWBrvl3fLLvxC6QMXdd9&si=Wl6T8DNqHkcPXDjW",
                    "/images/courses/course-18-commercial-design.jpeg",
                    5.0
                ),
                CreateCourse(
                    "دورة Motion Graphics باستخدام After Effects",
                    "دورة عربية لتعلم أساسيات الـMotion Graphics باستخدام Adobe After Effects، وتشرح كيفية إنشاء وتحريك العناصر والنصوص وإضافة المؤثرات وتحويل التصميمات الثابتة إلى محتوى متحرك.",
                    79.99m,
                    "Khater Academy",
                    "الجرافيك",
                    "https://www.youtube.com/playlist?list=PLlX1sKIV4qu9pagddJ1SrUfYrqnPulX-Z",
                    "/images/courses/course-19-motion-graphics.jpeg",
                    5.0
                ),

                // البرمجة
                CreateCourse(
                    "دورة أساسيات البرمجة باستخدام C++",
                    "دورة متكاملة لتأسيس المبتدئ في البرمجة باستخدام C++، تبدأ من أساسيات اللغة والمتغيرات وأنواع البيانات والعمليات، ثم الشروط والحلقات والدوال والمصفوفات والمؤشرات، وتساعد المتعلم على بناء أساس قوي قبل الانتقال إلى المفاهيم المتقدمة.",
                    49.99m,
                    "Elzero Web School",
                    "البرمجة",
                    "https://youtube.com/playlist?list=PLDoPjvoNmBAwy-rS6WKudwVeb_x63EzgS&si=xWa6wQTTVmqdaz21",
                    "/images/courses/course-20-cpp-basics.jpeg",
                    5.0
                ),
                CreateCourse(
                    "دورة البرمجة الكائنية OOP باستخدام C++",
                    "دورة متخصصة في البرمجة الكائنية باستخدام C++، تشرح المفاهيم الأساسية والمتقدمة مثل Classes وObjects وConstructors وInheritance وPolymorphism، مع التركيز على طريقة كتابة برامج منظمة وقابلة للتطوير.",
                    59.99m,
                    "Adel Nasim",
                    "البرمجة",
                    "https://youtube.com/playlist?list=PLCInYL3l2Aaiq1oLvi9TlWtArJyAuCVow&si=xQ6_XIAZIPhdQ6t_",
                    "/images/courses/course-21-cpp-oop.jpeg",
                    5.0
                ),
                CreateCourse(
                    "دورة كتابة الكود النظيف Clean Code",
                    "دورة تساعد المبرمج على كتابة كود واضح ومنظم وسهل القراءة والصيانة، وتتناول مبادئ مهمة لتحسين جودة الكود وتقليل التعقيد وجعل المشاريع البرمجية أكثر قابلية للتطوير.",
                    39.99m,
                    "عبد أبوغزالة",
                    "البرمجة",
                    "https://youtube.com/playlist?list=PLzhWJrmO-SPVEN5L1nQcu0ibKRAQ1sIl8&si=-9HAy0Krm_m1yMex",
                    "/images/courses/course-22-clean-code.jpeg",
                    5.0
                ),
                CreateCourse(
                    "دورة هياكل البيانات Data Structures",
                    "دورة متخصصة في هياكل البيانات تساعد المتعلم على فهم طرق تخزين وتنظيم البيانات واختيار الهيكل المناسب لكل مشكلة، وتشمل موضوعات مثل Stack وQueue وLinked List وTrees وSorting وSearching وHashing وGraphs.",
                    69.99m,
                    "Adel Nasim",
                    "البرمجة",
                    "https://youtube.com/playlist?list=PLCInYL3l2AajqOUW_2SwjWeMwf4vL4RSp&si=l3cwbsC3-oo4rFMQ",
                    "/images/courses/course-23-data-structures.jpeg",
                    5.0
                ),
                CreateCourse(
                    "دورة Git وGitHub للمبرمجين",
                    "دورة عملية لتعلم Git وGitHub وإدارة إصدارات المشاريع البرمجية، وإنشاء المستودعات ورفع الأكواد ومتابعة التعديلات والعمل على المشاريع بطريقة منظمة، وهي من المهارات الأساسية للمبرمج عند الانتقال للعمل على مشاريع حقيقية.",
                    34.99m,
                    "Elzero Web School",
                    "البرمجة",
                    "https://youtube.com/playlist?list=PLDoPjvoNmBAw4eOj58MZPakHjaO3frVMF&si=b8h9I0FW8GnWs0V_",
                    "/images/courses/course-24-git-github.jpeg",
                    4.8
                ),
                CreateCourse(
                    "دورة تعلم MySQL من الصفر",
                    "دورة متكاملة لتعلم MySQL وقواعد البيانات باللغة العربية، تبدأ من التعرف على MySQL وتجهيز بيئة العمل، ثم إنشاء قواعد البيانات والجداول والتعامل مع أنواع البيانات والقيود والعلاقات بين الجداول، وصولًا إلى الدوال والاستعلامات والـJoins، مما يجعلها مناسبة للمبرمج الذي يريد فهم التعامل مع قواعد البيانات بشكل عملي.",
                    54.99m,
                    "Elzero Web School",
                    "البرمجة",
                    "https://youtube.com/playlist?list=PLDoPjvoNmBAz6DT8SzQ1CODJTH-NIA7R9&si=RCp_8CmfVgiMlmJj",
                    "/images/courses/course-25-mysql.jpeg",
                    5.0
                ),

                // تطوير الذات
                CreateCourse(
                    "دورة التخطيط الاستراتيجي الشخصي",
                    "دورة تأسيسية في التخطيط الاستراتيجي الشخصي وإدارة الأهداف، وتساعد المتعلم على صياغة أهدافه وتنظيم حياته الشخصية والمهنية وتحديد الأولويات بشكل علمي وعملي.",
                    29.99m,
                    "قناة واعد",
                    "تطوير الذات",
                    "https://youtube.com/playlist?list=PLgVMEk4ai27T8-nR-m_zt341D4Mpn699y&si=TyNHGjiDfmVK26m1",
                    "/images/courses/course-26-personal-planning.jpeg",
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

        private static Course CreateCourse(string title, string description, decimal price, string instructorName, string category, string link, string imageUrl, double rating)
        {
            var course = new Course(title, description, price, instructorName, category, link, imageUrl);
            course.UpdateRating(rating);

            for (int i = 1; i <= 10; i++)
            {
                var lesson = new Lesson(
                    course.Id,
                    $"الدرس {i}: {title}",
                    15 + (i * 2),
                    link,
                    isFreePreview: i <= 2,
                    order: i,
                    link: link
                );
                course.AddLesson(lesson);
            }

            return course;
        }
    }
}
