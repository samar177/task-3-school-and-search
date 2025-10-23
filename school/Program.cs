namespace school
{
    class Student
    {
        public int StudentId { get; private set; }
        public string Name { get; set; }
        public int Age { get; set; }
        List<Course> EnrolledCourses { get; }

        public Student(int studentId, string name, int age)
        {
            StudentId = studentId;
            Name = name;
            Age = age;
            EnrolledCourses = new List<Course>();
        }
        public bool Enroll(Course course)
        {
            EnrolledCourses.Add(course);
            return true;
        }
        public string PrintDetails()
        {
            return $"ID: {StudentId}, Name: {Name}, Age: {Age}, Courses: {EnrolledCourses.Count}";
        }
    }

    class Instructor
    {
        public Instructor(int instructorId, string name, string specialization)
        {
            InstructorId = instructorId;
            Name = name;
            Specialization = specialization;
        }

        public int InstructorId { get; private set; }
        public string Name { get; private set; }
        public string Specialization { get; set; }
        public string PrintDetails()
        {
            return $"ID :{InstructorId}, Name:{Name}, Specialization: {Specialization}";
        }
    }
    class Course
    {
        public Course(int courseId, string title, Instructor instructor)
        {
            CourseId = courseId;
            Title = title;
            Instructor = instructor;
        }
        public int CourseId { get; private set; }
        public string Title { get; private set; }
        public Instructor Instructor { get; private set; }
        public string PrintDetails()
        {
            return $"ID :{CourseId}, Title:{Title}, Instructor: {Instructor.Name}";
        }
    }
    class StudentManager
    {
        public List<Student> Students = new List<Student>();
        public List<Course> Courses = new List<Course>();
        public List<Instructor> Instructors = new List<Instructor>();

        public StudentManager()
        {
            Students = new List<Student>();
            Courses = new List<Course>();
            Instructors = new List<Instructor>();
        }
        public bool AddStudent(Student student)
        {
            if (student == null) return false;
            Students.Add(student);
            return true;
        }
        public bool AddCourse(Course course)
        {
            if (course == null) return false;
            Courses.Add(course);
            return true;
        }
        public bool AddInstructor(Instructor instructor)
        {
            if (instructor == null) return false;
            Instructors.Add(instructor);
            return true;
        }
        public Student FindStudent(int studentId)
        {
            if (Students.Count == 0)
                return null;
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == studentId)
                    return Students[i];
            }
            return null;
        }
        public Course FindCourse(int courseId)
        {
            if (Courses.Count == 0)
                return null;
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == courseId)
                    return Courses[i];
            }
            return null;
        }
        public Instructor FindInstructor(int instructorId)
        {
            if (Instructors.Count == 0)
                return null;
            for (int i = 0; instructorId < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == instructorId)
                    return Instructors[i];
            }
            return null;
        }
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);

            Course course = FindCourse(courseId);
            if (studentId == null || courseId == null)
                return false;

            return student.Enroll(course);
        }
    }
    internal class Program
    {
        static void Main(string[] args)

        {
            StudentManager manager = new StudentManager();
            int selectednum = 0;
            do
            {
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find the student by id or name");
                Console.WriteLine("9. Fine the course by id or name");
                Console.WriteLine("10. Exit");
                Console.Write("Enter your selection ");
                selectednum = Convert.ToInt32(Console.ReadLine());
                switch (selectednum)
                {
                    case 1:
                        Console.WriteLine("enter student id ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter student name");
                        string name = Console.ReadLine();
                        Console.WriteLine("enter student age");
                        int age = Convert.ToInt32(Console.ReadLine());
                        Student newstudent = new Student(id, name, age);

                        if (!manager.AddStudent(newstudent))
                            Console.WriteLine("failed to add student");
                        else
                            Console.WriteLine("student added successfully");
                        break;
                    case 2:
                        Console.WriteLine("enter instructor id ");
                        int idInstructor = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter instructor name ");
                        string nameInstructor = Console.ReadLine();
                        Console.WriteLine("enter instructor specialization");
                        string specialization = Console.ReadLine();
                        Instructor newinstructor = new Instructor(idInstructor, nameInstructor, specialization);
                        if (!manager.AddInstructor(newinstructor))
                            Console.WriteLine("failed to add instructor ");
                        else
                            Console.WriteLine("instructor added successfully");
                        break;
                    case 3:
                        Console.WriteLine("enter course id ");
                        int idCourse = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter course title");
                        string title = Console.ReadLine();
                        Console.WriteLine("Enter instructor id: ");
                        int instructorId = Convert.ToInt32(Console.ReadLine());

                        Instructor instructor = manager.FindInstructor(instructorId);
                        if (instructor == null)
                        {
                            Console.WriteLine("Instructor not found. Please add instructor first.");
                            break;
                        }
                        Course newCourse = new Course(idCourse, title, instructor);

                        if (!manager.AddCourse(newCourse))
                            Console.WriteLine("Failed to add course.");
                        else
                            Console.WriteLine("Course added successfully.");
                        break;
                    case 4:
                        Console.WriteLine("enter student id");
                        int ids = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter course id ");
                        int idc = Convert.ToInt32(Console.ReadLine());
                        if (!manager.EnrollStudentInCourse(ids, idc))
                            Console.WriteLine("Enroll Student In Course failed");
                        else
                            Console.WriteLine("Enroll Student In Course successfully");

                        break;
                    case 5:
                        if (manager.Students.Count == 0)
                            Console.WriteLine("No students found.");
                        else
                            foreach (var s in manager.Students)
                                Console.WriteLine(s.PrintDetails());
                        break;
                    case 6:
                        if (manager.Courses.Count == 0)
                            Console.WriteLine("No courses found.");
                        else
                            foreach (var c in manager.Courses)
                                Console.WriteLine(c.PrintDetails());

                        break;
                    case 7:
                        if (manager.Instructors.Count == 0)
                            Console.WriteLine("No instructors found.");
                        else
                            foreach (var i in manager.Instructors)
                                Console.WriteLine(i.PrintDetails());
                        break;
                    case 8:
                        Console.WriteLine("Search student by (1) id or (2) Name?");
                        int choice = Convert.ToInt32(Console.ReadLine());

                        if (choice == 1)
                        {
                            Console.Write("Enter student id: ");
                            int searchId = Convert.ToInt32(Console.ReadLine());
                            Student findstudent = manager.FindStudent(searchId);
                            if (findstudent == null)
                                Console.WriteLine("Student not found.");
                            else
                                Console.WriteLine(findstudent.PrintDetails());
                        }
                        else if (choice == 2)
                        {
                            Console.Write("Enter student name: ");
                            string searchName = Console.ReadLine();

                            Student studentByName = null;

                            foreach (var student in manager.Students)
                            {
                                if (student.Name == searchName)
                                {
                                    studentByName = student;
                                    break;
                                }
                            }

                            if (studentByName == null)
                                Console.WriteLine("Student not found.");
                            else
                                Console.WriteLine(studentByName.PrintDetails());
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice.");
                        }
                        break;
                    case 9:
                        Console.WriteLine("Search course by (1) id or (2) Title?");
                        int choiceCourse = Convert.ToInt32(Console.ReadLine());

                        if (choiceCourse == 1)
                        {
                            Console.Write("Enter Course ID: ");
                            int searchId = Convert.ToInt32(Console.ReadLine());
                            Course foundCourse = manager.FindCourse(searchId);
                            if (foundCourse == null)
                                Console.WriteLine("Course not found.");
                            else
                                Console.WriteLine(foundCourse.PrintDetails());
                        }
                        else if (choiceCourse == 2)
                        {
                            Console.Write("Enter course title: ");
                            string searchTitle = Console.ReadLine();

                            Course courseByName = null;

                            foreach (var course in manager.Courses)
                            {
                                if (course.Title == searchTitle)
                                {
                                    courseByName = course;
                                    break;
                                }
                            }
                            if (courseByName == null)
                                Console.WriteLine("Course not found.");
                            else
                                Console.WriteLine(courseByName.PrintDetails());
                        }
                        break;
                    case 10:
                        Console.WriteLine("Exiting program");
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            } while (selectednum != 10);

        }
    }

}
