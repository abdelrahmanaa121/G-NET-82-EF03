using G_NET_82_EF03.DbContexts;
using G_NET_82_EF03.Models;
using Microsoft.EntityFrameworkCore;

namespace G_NET_82_EF03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n===== CREATE =====");
            Console.WriteLine("\n-- 1) Add instructor");
            AddInstructor("Mona Adel", "mona.adel@learn.com", "trainer");//okk
            AddInstructor("Mona Adel", "mona.adel@learn.com", "trainer");  //no
            AddInstructor("", "x@x.com", null);//no

            Console.WriteLine("\n-- 2) Add course");
            AddCourse("Docker for .NET", "Containers 101", 750m, Courselevel.Intermediate, 1, 2); //okk
            AddCourse("Ghost Course", null, 100m, Courselevel.Beginner, 999, 2); //no
            AddCourse("Ghost Course 2", null, 100m, Courselevel.Beginner, 1, 999);//no
            AddCourse("", null, 100m, Courselevel.Beginner, 1, 2); //no
            AddCourse("Bad Price", null, -5m, Courselevel.Beginner, 1, 2);//no

            Console.WriteLine("\n-- 3) Add several students");
            AddStudents();

            Console.WriteLine("\n-- 4) Enroll a student");
            EnrollStudent(4, 1);//okk
            EnrollStudent(1, 1);//no
            EnrollStudent(1, 4);//no
            EnrollStudent(999, 1);//no
            EnrollStudent(1, 999);//no

            Console.WriteLine("\n===== READ =====");

            Console.WriteLine("\n-- 5) Find a course");
            FindCourse(3, "EFCore");//okk    
            FindCourse(999, "Title");//no

            Console.WriteLine("\n-- 6) Filter courses");
            Filtercourses(400m, 1000m); //okk    
            Filtercourses(5000m, 9000m);    //no
            Filtercourses(1000m, 400m);     // no

            Console.WriteLine("\n-- 7) Sub-categories");
            PrintSubCategory(1);       // okk
            PrintSubCategory(3);       //no
            PrintSubCategory(999);     //no
            PrintTopLevelCategories();

            Console.WriteLine("\n-- 8) Course roster");
            PrintCourseRoster(1);       
            PrintCourseRoster(4);       
            PrintCourseRoster(999);

            Console.WriteLine("\n===== UPDATE =====");

            Console.WriteLine("\n-- 9) Change a price");
            ChangePrice(1, 550m);      
            ChangePrice(999, 100m);     
            ChangePrice(1, -10m);

            Console.WriteLine("\n===== BULK OPERATIONS =====");

            Console.WriteLine("\n-- 15) Bulk price raise");
            BulkRaisePrice(Courselevel.Beginner, 10);

            Console.WriteLine("\n-- 16) Bulk delete (Dropped enrollments)");
            BulkDeleteDropped();
        }
        static void AddInstructor(string fullName,string email,string? bio) 
        {
            using var db = new AppContexts();
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Invalid input: full name and email are required");
                return;
            }
            if (db.instructors.Any(i=>i.Email==email))
            {
                Console.WriteLine($"An instructor with email '{email}' already exists.");
                return;
            }
            var instructor = new Instructor
            {
                FullName = fullName,
                Email = email,
                Bio = bio,
                JoinedAt=DateTime.Now
            };
            db.instructors.Add(instructor);
            db.SaveChanges();
            Console.WriteLine($"Instructor added. Generated Id = {instructor.ID}");
        }
        static void AddCourse(string title, string description, decimal price, Courselevel courselevel, int instructorid, int categoryid)
        {
            using var db = new AppContexts();
            if (string.IsNullOrWhiteSpace(title) || price<0)
            {
                Console.WriteLine("Invalid input: title is required and price cannot be negative.");
                return;
            }
            if (!db.instructors.Any(i=>i.ID==instructorid))
            {
                Console.WriteLine($"Instructor {instructorid} does not exist.");
                return;
            }
            if (!db.categories.Any(c=>c.ID==categoryid))
            {
                Console.WriteLine($"Category {categoryid} does not exist.");
                return;
            }
            var course = new Course
            {
                Title = title,
                Decription = description,
                Price = price,
                Level = courselevel,
                IsPublished = false,
                PublishedAt = null,
                InstructorID = instructorid,
                CategoryID = categoryid
            };
            db.courses.Add(course);
            db.SaveChanges();
            Console.WriteLine($"Course added. Generated Id = {course.ID}");
        }
        static void AddStudents()
        {
            using var db = new AppContexts();
            var suffix = Guid.NewGuid().ToString("N").Substring(0, 6);
            var students = new List<Student>
            {
                new Student { Name = "Khaled Zaki", Email = $"khaled.{suffix}@student.com", DOB = new DateTime(2000, 8, 8) },
                new Student { Name = "Laila Nabil", Email = $"laila.{suffix}@student.com",  DOB = new DateTime(2001, 2, 17) },
                new Student { Name = "Tamer Hosny", Email = $"tamer.{suffix}@student.com",  DOB = new DateTime(1997, 12, 1) }
            };
            db.students.AddRange(students);
            db.SaveChanges();
            foreach (var s in students)
            {
                Console.WriteLine($"Student '{s.Name}' added. Generated Id = {s.ID}");
            }
        }
        static void EnrollStudent(int studentId,int CourseId)
        {
            using var db = new AppContexts();
            if (!db.students.Any(c=>c.ID==studentId))
            {
                Console.WriteLine($"Refused: student {studentId} does not exist.");
                return;
            }
            var course = db.courses.Find(CourseId);
            if (course is null)
            {
                Console.WriteLine($"Refused: course {CourseId} does not exist.");
                return;
            }
            if (!course.IsPublished)
            {
                Console.WriteLine($"Refused: course '{course.Title}' is not published yet.");
                return;
            }
            if (!db.enrollments.Any(e=>e.StudentID==studentId && e.CourseID==CourseId))
            {
                Console.WriteLine($"Refused: student {studentId} is already enrolled in '{course.Title}'.");
                return;
            }
            var enrollment = new Enrollment
            {
                StudentID = studentId,
                CourseID = CourseId,
                EnrolledAt = DateTime.Now,
                ProgressPercentage = 0,
                Status = EnrollmentStatus.Active
            };
            db.enrollments.Add(enrollment);
            db.SaveChanges();
            Console.WriteLine($"Student {studentId} enrolled in '{course.Title}' successfully.");
        }
        static void FindCourse(int CourseId,string title)
        {
            using var db = new AppContexts();
            var byID = db.courses.Find(CourseId);
            if (byID is null)
            {
                Console.WriteLine($"By Id:course {CourseId} not found.");
            }
            else
                Console.WriteLine($"By Id:[{byID.ID}] {byID.Title} - {byID.Level} - {byID.Price:N2}");
            var bytitle = db.courses.FirstOrDefault(c => c.Title == title);
            if (bytitle is null)
            {
                Console.WriteLine($"By Title: '{title}' not found.");
            }
            else 
                Console.WriteLine($"By Title: [{bytitle.ID}] {bytitle.Title} - {bytitle.Level} - {bytitle.Price:N2}");

        }
        static void Filtercourses(decimal min,decimal max)
        {
            using var db = new AppContexts();
            if (min<0)
            {
                Console.WriteLine("Invalid range: min must be >= 0 and max must be >= min.");
                return;
            }
            var course = db.courses
                .Where(c => c.Price >= min && c.Price <= max)
                .OrderByDescending(c => c.Price)
                .Select(c => new { c.Title, c.Level, c.Price }).ToList();
            if (course.Count == 0)
            {
                Console.WriteLine($"No courses priced between {min:N2} and {max:N2}.");
                return;
            }

            Console.WriteLine($"Courses priced between {min:N2} and {max:N2}:");
            foreach (var c in course)
            {
                Console.WriteLine($"  {c.Title,-28} {c.Level,-13} {c.Price,10:N2}");
            }
        }
        static void PrintSubCategory(int parentId) 
        {
            using var db = new AppContexts();
            var parents = db.categories.Find(parentId);
            if (parents is null)
            {
                Console.WriteLine($"Category {parentId} not found.");
                return;
            }
            var sub = db.categories
                .Where(c => c.ParentCategoryID == parentId)
                .Select(c => c.Name)
                .ToList();
            if (sub.Count==0)
            {
                Console.WriteLine($"'{parents.Name}' has no sub-categories.");
                Console.WriteLine($"'{parents.Name}' has no sub-categories.");

            }
            Console.WriteLine($"Direct sub-categories of '{parents.Name}':");
            foreach (var name in sub)
                Console.WriteLine($"  - {name}");
        }
        static void PrintTopLevelCategories()
        {
            using var db = new AppContexts();

            var top = db.categories
                .Where(c => c.ParentCategoryID == null)
                .Select(c => c.Name)
                .ToList();

            Console.WriteLine("Top-level categories:");
            foreach (var name in top)
                Console.WriteLine($"  - {name}");
        }
        static void PrintCourseRoster(int courseId)
        {
            using var db = new AppContexts();

            var course = db.courses.Find(courseId);
            if (course is null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }

            List<int> studentIds = db.enrollments
                .Where(e => e.CourseID == courseId)
                .Select(e => e.StudentID)
                .ToList();

            Console.WriteLine($"Course '{course.Title}' has {studentIds.Count} enrolled student(s).");

            if (studentIds.Count == 0)
                return;

            var names = db.students
                .Where(s => studentIds.Contains(s.ID))
                .OrderBy(s => s.Name)
                .Select(s => s.Name)
                .ToList();

            foreach (var name in names)
                Console.WriteLine($"  - {name}");
        }
        static void ChangePrice(int courseId, decimal newPrice)
        {
            using var db = new AppContexts();

            if (newPrice < 0)
            {
                Console.WriteLine("Invalid input: price cannot be negative.");
                return;
            }

            var course = db.courses.Find(courseId);
            if (course is null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }

            var oldPrice = course.Price;
            course.Price = newPrice;

            db.SaveChanges();

            Console.WriteLine($"'{course.Title}' price changed: {oldPrice:N2} -> {course.Price:N2}");
        }
        static void BulkRaisePrice(Courselevel level, int percent)
        {
            using var db = new AppContexts();

            if (percent <= 0)
            {
                Console.WriteLine("Invalid input: percent must be greater than 0.");
                return;
            }

            var factor = 1m + percent / 100m;  

            int affected = db.courses
                .Where(c => c.IsPublished && c.Level == level)
                .ExecuteUpdate(s => s.SetProperty(c => c.Price, c => c.Price * factor));

            Console.WriteLine($"Price raised by {percent}% for published {level} courses. Affected rows: {affected}");
        }
        static void BulkDeleteDropped()
        {
            using var db = new AppContexts();

            int affected = db.enrollments
                .Where(e => e.Status == EnrollmentStatus.Dropped)
                .ExecuteDelete();

            Console.WriteLine($"Dropped enrollments deleted. Affected rows: {affected}");
        }
    }
}
