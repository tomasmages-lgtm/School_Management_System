namespace School_Management_System
{
    class Student
    {
        int id;
        string name;
        int age;
        List<Course> courses;
        static int GenerateStudentID = 1;

        public Student()
        {
            courses = new List<Course>();
        }
        public string Name
        {
            set
            {
                name = value;
                id = GenerateStudentID;
                GenerateStudentID++;
            }
            get
            {
                return name;
            }
        }
        public int Age
        {
            set
            {
                if (value >= 18 && value <= 60) { age = value; }
            }
            get
            {
                return age;
            }
        }
        public int Id
        {
            get
            {
                return id;
            }
        }
        public List<Course> Courses
        {
            get
            {
                return courses;
            }
        }

        public bool EnrollCourse(Course course)
        {

            if (this.Courses.Count == 0)
            {
                this.Courses.Add(course);
                return true;
            }
            for (int i = 0; i < this.courses.Count; i++)
            {
                if (this.courses[i].Id == course.Id)
                {
                    return false;
                }
            }
            this.courses.Add(course);
            return true;
        }

        public void DisplayStudentData()
        {
            Console.Write("\nStudent Data : \n");
            Console.Write($"Student id : {id}\nStudent name : {name}\nStudent age : {age}\n");
            Console.WriteLine("-----------");
            Console.Write("Details for His/Her Courses : => \n");
            if (courses.Count == 0)
            {
                Console.WriteLine("No Courses Yet!");
            }
            else
            {
                for (int i = 0; i < this.courses.Count; i++)
                {
                    courses[i].DisplayCourseData();
                    Console.WriteLine("-----------");
                }
            }
        }
    }
    class Course
    {
        int id;
        string title;
        Instructor instructor;
        static int GenerateCourseId = 2001;

        public Course()
        {
            instructor = new Instructor();
        }

        public string Title
        {
            set
            {
                title = value;
                id = GenerateCourseId;
                GenerateCourseId++;
            }
            get
            {
                return title;
            }
        }
        public int Id
        {
            get { return id; }
        }

        public Instructor Instructor
        {
            set
            {
                instructor = value;
            }
            get
            {
                return instructor;
            }

        }
        public void DisplayCourseData()
        {
            Console.Write($"Course id : {id}\nCourse title : {title}\n");
            Console.Write("Details for its instructor => \n");
            instructor.DisplayInstructorData();
        }

    };

    class Instructor
    {
        int id;
        string name;
        string specialization;
        static int GenerateInstructorId = 1001;

        public string Name
        {
            set
            {
                name = value;
                id = GenerateInstructorId;
                GenerateInstructorId++;
            }
            get
            {
                return name;
            }
        }
        public int Id
        {
            get
            {
                return id;
            }
        }
        public string Specialization
        {
            set
            {
                specialization = value;
            }
            get
            {
                return specialization;
            }
        }

        public void DisplayInstructorData()
        {
            Console.Write($"Instructor id : {id}\nInstructor name : {name}\nInstructor Specialization {specialization}\n");

        }

    }
    class StudentManager
    {
        List<Student> students;
        List<Course> courses;
        List<Instructor> instructors;

        public StudentManager()
        {
            students = new List<Student>();
            courses = new List<Course>();
            instructors = new List<Instructor>();
        }
        public List<Student> Students { get { return students; } }
        public List<Course> Courses { get { return courses; } }

        public List<Instructor> Instructors { get { return instructors; } }

        public bool AddStudent(Student student)
        {
            if (students.Count == 0)
            {
                students.Add(student);
                return true;
            }
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].Name == student.Name)
                {
                    return false;
                }
            }
            students.Add(student);
            return true;
        }

        public bool AddCourse(Course course)
        {
            if (courses.Count == 0)
            {
                courses.Add(course);
                return true;
            }
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].Title == course.Title)
                {
                    return false;
                }
            }
            courses.Add(course);
            return true;
        }

        public bool AddInstructor(Instructor instructor)
        {
            if (instructors.Count == 0)
            {
                instructors.Add(instructor);
                return true;
            }
            for (int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].Name == instructor.Name)
                {
                    return false;
                }
            }
            instructors.Add(instructor);
            return true;
        }

        public Student FindStudent(int id)
        {
            Student flag = null;
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].Id == id)
                {
                    flag = students[i];
                    break;
                }
            }
            return flag;
        }

        public Course FindCourse(int id)
        {
            Course flag = null;
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].Id == id)
                {
                    flag = courses[i];
                    break;
                }
            }
            return flag;
        }
        public Instructor FindInstructor(int id)
        {
            Instructor flag = null;
            for (int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].Id == id)
                {
                    flag = instructors[i];
                    break;
                }
            }
            return flag;
        }
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            bool flage = false;
            if (FindStudent(studentId) != null && FindCourse(courseId) != null)
            {
                flage = FindStudent(studentId).EnrollCourse(FindCourse(courseId));
            }
            return flage;
        }

        public void ShowAllStudents()
        {
            for (int i = 0; i < students.Count; i++)
            {
                students[i].DisplayStudentData();
            }
        }
        public bool IsEnrolled(int studentId, int courseId) //For Bonus
        {
            if (FindStudent(studentId) != null && FindCourse(courseId) != null)
            {
                Student student = FindStudent(studentId);
                for (int i = 0; i < student.Courses.Count; i++)
                {
                    if (student.Courses[i].Id == courseId)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public Instructor CatchInstructor(string courseTitle)
        { //For Bonus
            Instructor instructor = null;
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].Title == courseTitle)
                {
                    instructor = courses[i].Instructor;
                    break;
                }
            }
            return instructor;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            StudentManager ManagingSystem = new StudentManager();
            int PickedNumber;
            do
            {
                Console.WriteLine("\n*************************************");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student In Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student By (Id/Name)");
                Console.WriteLine("9. Find Course By (Id/Name)");
                Console.WriteLine("10. Check Student in Course");  //bonus
                Console.WriteLine("11. Get Instructor For this Course");      // bonus
                Console.WriteLine("12. Exit");
                Console.WriteLine("*************************************\n");
                Console.Write("Pick your option : ");
                PickedNumber = Convert.ToInt32(Console.ReadLine());
                switch (PickedNumber)
                {
                    case 1:
                        {
                            Student student = new Student();

                            Console.Write("Student Name: ");
                            student.Name = Console.ReadLine();

                            Console.Write("Student Age: ");
                            student.Age = Convert.ToInt32(Console.ReadLine());
                            if (ManagingSystem.AddStudent(student))
                            {
                                ManagingSystem.AddStudent(student);
                                Console.WriteLine("Student Added✅");
                            }
                            else
                            {
                                Console.WriteLine("Student Already In System ❗");
                            }
                            break;
                        }
                    case 2:
                        {
                            Instructor instructor = new Instructor();

                            Console.Write("Instructor Name: ");
                            instructor.Name = Console.ReadLine();

                            Console.Write("Instructor Specialization: ");
                            instructor.Specialization = Console.ReadLine();
                            if (ManagingSystem.AddInstructor(instructor))
                            {
                                ManagingSystem.AddInstructor(instructor);
                                Console.WriteLine("Instructor Added✅");
                            }
                            else
                            {

                                Console.WriteLine("Student Already In System ❗");
                            }
                            break;
                        }
                    case 3:
                        {
                            Course course = new Course();
                            Console.Write("Course Title: ");
                            course.Title = Console.ReadLine();
                            Console.Write("Instructor Id: ");
                            int InstructorId = Convert.ToInt32(Console.ReadLine());
                            if (ManagingSystem.FindInstructor(InstructorId) != null)
                            {
                                course.Instructor = ManagingSystem.FindInstructor(InstructorId);
                                ManagingSystem.AddCourse(course);
                                Console.WriteLine("Course Added✅");
                            }
                            else
                            {
                                Console.WriteLine("No Instructor Provided ❌");
                            }
                            break;
                        }
                    case 4:
                        {
                            Console.Write("Student Id: ");
                            int StudentId = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Course Id: ");
                            int CourseId = Convert.ToInt32(Console.ReadLine());

                            if (ManagingSystem.FindCourse(CourseId) == null || ManagingSystem.FindStudent(StudentId) == null)
                            {
                                Console.WriteLine("Enrollment Faild ❌ (Plz Write Correct ID )");
                            }
                            else
                            {
                                if (ManagingSystem.EnrollStudentInCourse(StudentId, CourseId))
                                {
                                    Console.WriteLine("Enrolled Succeded ✅");
                                }
                                else
                                {
                                    Console.WriteLine("Enrolled Before ❌");
                                }
                            }
                            break;
                        }
                    case 5:
                        {
                            if (ManagingSystem.Students.Count == 0)
                            {
                                Console.WriteLine("No Students Yet in System");
                            }
                            else
                            {
                                for (int i = 0; i < ManagingSystem.Students.Count; i++)
                                {
                                    Console.Write($"Student[{i + 1}] -> ");

                                    ManagingSystem.Students[i].DisplayStudentData();
                                    Console.WriteLine("---------------------------------");
                                }
                            }
                            break;
                        }
                    case 6:
                        {
                            if (ManagingSystem.Courses.Count == 0)
                            {
                                Console.WriteLine("No Courses Yet in System");
                            }
                            else
                            {
                                for (int i = 0; i < ManagingSystem.Courses.Count; i++)
                                {
                                    Console.Write($"Course[{i + 1}] -> ");

                                    ManagingSystem.Courses[i].DisplayCourseData();

                                    Console.WriteLine("---------------------------------");
                                }
                            }

                            break;
                        }
                    case 7:
                        {
                            if (ManagingSystem.Instructors.Count == 0)
                            {
                                Console.WriteLine("No Instructors Yet in System");
                            }
                            else
                            {
                                for (int i = 0; i < ManagingSystem.Instructors.Count; i++)
                                {
                                    Console.Write($"Instructor[{i + 1}] -> ");

                                    ManagingSystem.Instructors[i].DisplayInstructorData();

                                    Console.WriteLine("---------------------------------");
                                }
                            }
                            break;
                        }
                    case 8:
                        {
                            Console.WriteLine("Insert the Id or Name for search about Student: ");

                            string input = Console.ReadLine();

                            int FindStudent = -1;

                            if (int.TryParse(input, out int ConvertedNumber))
                            {
                                for (int i = 0; i < ManagingSystem.Students.Count; i++)
                                {
                                    if (ManagingSystem.Students[i].Id == ConvertedNumber)
                                    {
                                        FindStudent = i;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                for (int i = 0; i < ManagingSystem.Students.Count; i++)
                                {
                                    if (ManagingSystem.Students[i].Name == input)
                                    {
                                        FindStudent = i;
                                        break;
                                    }
                                }
                            }

                            if (FindStudent != -1)
                            {
                                ManagingSystem.Students[FindStudent].DisplayStudentData();
                            }
                            else
                            {
                                Console.WriteLine("No Student Found❌");
                            }

                            break;
                        }
                    case 9:
                        {
                            Console.WriteLine("Insert the Id or Name for search about course: ");

                            string input = Console.ReadLine();

                            int FindCourse = -1;

                            if (int.TryParse(input, out int ConvertedNumber))
                            {
                                for (int i = 0; i < ManagingSystem.Courses.Count; i++)
                                {
                                    if (ManagingSystem.Courses[i].Id == ConvertedNumber)
                                    {
                                        FindCourse = i;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                for (int i = 0; i < ManagingSystem.Courses.Count; i++)
                                {
                                    if (ManagingSystem.Courses[i].Title == input)
                                    {
                                        FindCourse = i;
                                        break;
                                    }
                                }
                            }

                            if (FindCourse != -1)
                            {
                                ManagingSystem.Courses[FindCourse].DisplayCourseData();
                            }
                            else
                            {
                                Console.WriteLine("No Course Found❌");
                            }

                            break;
                        }
                    case 10:
                        {
                            Console.Write("insert Student Id : ");
                            int StudentId = Convert.ToInt32(Console.ReadLine());
                            Console.Write("insert Course Id : ");
                            int courseId = Convert.ToInt32(Console.ReadLine());
                            if (ManagingSystem.IsEnrolled(StudentId, courseId))
                            {
                                Console.WriteLine($"student {ManagingSystem.FindStudent(StudentId).Name} is Enrolled ✅");
                            }
                            else
                            {
                                Console.WriteLine("Not Found ❌");
                            }
                            break;
                        }
                    case 11:
                        {
                            Console.Write("insert the Course Title plz: ");
                            string CourseTitle = Console.ReadLine();
                            if (ManagingSystem.CatchInstructor(CourseTitle) != null)
                            {
                                Instructor instructor = ManagingSystem.CatchInstructor(CourseTitle);
                                Console.WriteLine($"Instructor Name -> {instructor.Name}");
                            }
                            else
                            {
                                Console.WriteLine("This Course Not Provided ❌");
                            }
                            break;
                        }
                    case 12:
                        {
                            Console.WriteLine("Exite From System🛑");
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Invalid Option❌");
                            break;
                        }
                }
            } while (PickedNumber != 12);
        }
    }
}