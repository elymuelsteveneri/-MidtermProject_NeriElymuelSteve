using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Text.Json;

namespace midermproject_neri
{
	enum MenuOption
	{
		RegisterStudent = 1,
		EnrollSubjects,
		EnterGrades,
		ShowGradesByStudent,
		Exit
	}

	enum Course
	{
		BSIT = 1,
		BSME
	}

	enum YearLevel
	{
		FirstYear = 1,
		SecondYear,
		ThirdYear,
		FourthYear
	}

	class Subject
	{
		public string SubjectID { get; set; }
		public string SubjectName { get; set; }
		public double Grade { get; set; } = 0;
	}

	class Student
	{
		public string FirstName { get; set; }
		public string MiddleInitial { get; set; }
		public string LastName { get; set; }
		public string Birthdate { get; set; }
		public int Age { get; set; }
		public string Address { get; set; }
		public string ContactNumber { get; set; }
		public Course Course { get; set; }
		public YearLevel Year { get; set; }

		public List<Subject> Subjects { get; set; } = new List<Subject>();
	}


	class FilePaths
	{
		public const string StudentsFile =
			@"A:\VSs\RegistredStudents\Students.txt";
	}

	class Program
	{
		static List<Student> students = new List<Student>();

		static void Main()
		{
			LoadStudents();

			bool exit = false;

			while (!exit)
			{
				ShowMainMenu();
				MenuOption choice = (MenuOption)EnterMenuChoice();

				switch (choice)
				{
					case MenuOption.RegisterStudent:
						RegisterStudent();
						break;

					case MenuOption.EnrollSubjects:
						EnrollSubjects();
						break;

					case MenuOption.EnterGrades:
						EnterGrades();
						break;

					case MenuOption.ShowGradesByStudent:
						ShowGradesByStudent();
						break;

					case MenuOption.Exit:
						Console.WriteLine("Exiting program...");
						exit = true;
						break;
				}

				if (!exit)
				{
					Console.WriteLine("\nPress any key to continue...");
					Console.ReadKey();
					Console.Clear();
				}
			}
		}

		static void ShowMainMenu()
		{
			Console.WriteLine("╔════════════════════════════════╗");
			Console.WriteLine("║            MAIN MENU           ║");
			Console.WriteLine("╠════════════════════════════════╣");
			Console.WriteLine("║    1. REGISTER STUDENT         ║");
			Console.WriteLine("║    2. ENROLL STUDENT SUBJECTS  ║");
			Console.WriteLine("║    3. ENTER GRADES             ║");
			Console.WriteLine("║    4. SHOW GRADES BY STUDENT   ║");
			Console.WriteLine("║    5. EXIT                     ║");
			Console.WriteLine("╚════════════════════════════════╝");
		}

		static int EnterMenuChoice()
		{
			while (true)
			{
				Console.Write("Enter your choice (1-5): ");

				if (int.TryParse(Console.ReadLine(), out int choice) &&
					choice >= 1 && choice <= 5)
					return choice;

				Console.WriteLine("Invalid choice.");
			}
		}

		static void RegisterStudent()
		{
			Console.Clear();
			Console.WriteLine("===== REGISTER STUDENT =====");

			string firstName = EnterName("First Name");
			string middleInitial = EnterMiddleInitial();
			string lastName = EnterName("Last Name");

			bool isDuplicate = false;

			foreach (Student st in students)
			{
				if (st.FirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase) &&
					st.MiddleInitial.Equals(middleInitial, StringComparison.OrdinalIgnoreCase) &&
					st.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase))
				{
					isDuplicate = true;
					break;
				}
			}

			if (isDuplicate)
			{
				Console.WriteLine("\nThis student is already registered!");
				return;
			}

			Student s = new Student
			{
				FirstName = firstName,
				MiddleInitial = middleInitial,
				LastName = lastName
			};

			s.Address = EnterAddress();
			s.ContactNumber = EnterContactNumber();
			s.Course = EnterCourse();
			s.Year = EnterYearLevel();

			DateTime birthdate = EnterBirthdate(out int age);
			s.Birthdate = birthdate.ToString("MM/dd/yyyy");
			s.Age = age;

			students.Add(s);

			SaveStudents();

			Console.WriteLine("\nStudent Registered Successfully!");
		}

		static void EnrollSubjects()
		{
			if (students.Count == 0)
			{
				Console.WriteLine("No students registered.");
				return;
			}

			Student student = SelectStudent();

			bool enrolling = true;

			while (enrolling)
			{
				Subject sub = new Subject();

				Console.Write("Enter Subject ID: ");
				sub.SubjectID = Console.ReadLine().ToUpper();

				Console.Write("Enter Subject Name: ");
				sub.SubjectName = Console.ReadLine().ToUpper();

				bool duplicate = false;

				foreach (Subject existing in student.Subjects)
				{
					if (existing.SubjectID == sub.SubjectID)
					{
						duplicate = true;
						break;
					}
				}

				if (duplicate)
				{
					Console.WriteLine("Subject already enrolled!");
				}
				else
				{
					student.Subjects.Add(sub);
					Console.WriteLine("Subject added successfully.");
				}

				Console.Write("Enroll another subject? (Y/N): ");
				enrolling = Console.ReadLine().Trim().ToUpper() == "Y";
			}

			SaveStudents();
		}

		static void EnterGrades()
		{
			if (students.Count == 0)
			{
				Console.WriteLine("No students registered.");
				return;
			}

			Student student = SelectStudent();

			if (student.Subjects.Count == 0)
			{
				Console.WriteLine("This student has no subjects enrolled.");
				return;
			}

			foreach (Subject sub in student.Subjects)
			{
				double grade;

				while (true)
				{
					Console.Write($"Enter grade for {sub.SubjectName} (1.0 - 5.0): ");

					if (double.TryParse(Console.ReadLine(), out grade) &&
						grade >= 1 && grade <= 5)
					{
						sub.Grade = Math.Round(grade, 2);
						break;
					}

					Console.WriteLine("Invalid grade.");
				}
			}

			SaveStudents();

			Console.WriteLine("Grades recorded successfully!");
		}

		static void ShowGradesByStudent()
		{
			if (students.Count == 0)
			{
				Console.WriteLine("No students registered.");
				return;
			}

			Student student = SelectStudent();

			Console.WriteLine($"\n{student.LastName}, {student.FirstName}");
			Console.WriteLine($"{student.Course} - {student.Year}\n");

			if (student.Subjects.Count == 0)
			{
				Console.WriteLine("No subjects enrolled yet.");
				return;
			}

			foreach (Subject sub in student.Subjects)
			{
				Console.WriteLine(sub.SubjectName.PadRight(30) + " : " + sub.Grade.ToString("0.00"));
			}
		}

		static Student SelectStudent()
		{
			Console.WriteLine("Select Student:");

			for (int i = 0; i < students.Count; i++)
			{
				Console.WriteLine($"{i + 1}. {students[i].FirstName} {students[i].LastName}");
			}

			while (true)
			{
				Console.Write("Choice: ");

				if (int.TryParse(Console.ReadLine(), out int choice) &&
					choice >= 1 && choice <= students.Count)
					return students[choice - 1];

				Console.WriteLine("Invalid selection.");
			}
		}

		static string EnterName(string field)
		{
			while (true)
			{
				Console.Write($"{field}: ");
				string input = Console.ReadLine();

				if (!string.IsNullOrWhiteSpace(input) && !Regex.IsMatch(input, @"\d"))
					return input.ToUpper();

				Console.WriteLine("Invalid input.");
			}
		}

		static string EnterMiddleInitial()
		{
			while (true)
			{
				Console.Write("Middle Initial: ");
				string input = Console.ReadLine();

				if (Regex.IsMatch(input, @"^[A-Za-z]$"))
					return input.ToUpper() + ".";

				Console.WriteLine("Enter one letter only.");
			}
		}

		static string EnterAddress()
		{
			Console.Write("Address: ");
			return Console.ReadLine().ToUpper();
		}

		static DateTime EnterBirthdate(out int age)
		{
			while (true)
			{
				Console.Write("Birthdate (MM/DD/YYYY): ");
				string input = Console.ReadLine();

				if (DateTime.TryParseExact(input, "MM/dd/yyyy",
					CultureInfo.InvariantCulture,
					DateTimeStyles.None,
					out DateTime birthdate))
				{
					DateTime today = DateTime.Today;

					age = today.Year - birthdate.Year;

					if (birthdate > today.AddYears(-age))
						age--;

					Console.WriteLine("Age: " + age);

					return birthdate;
				}

				Console.WriteLine("Invalid format.");
			}
		}

		static string EnterContactNumber()
		{
			while (true)
			{
				Console.Write("Contact Number (11 digits): ");
				string input = Console.ReadLine();

				if (Regex.IsMatch(input, @"^\d{11}$"))
					return input;

				Console.WriteLine("Invalid number.");
			}
		}

		static Course EnterCourse()
		{
			while (true)
			{
				Console.WriteLine("(1) BSIT - INFORMATION TECHNOLOGY");
				Console.WriteLine("(2) BSME - MECHANICAL ENGINEERING");

				if (int.TryParse(Console.ReadLine(), out int choice) &&
					choice >= 1 && choice <= 2)
					return (Course)choice;

				Console.WriteLine("Invalid choice.");
			}
		}

		static YearLevel EnterYearLevel()
		{
			while (true)
			{
				Console.WriteLine("(1) 1st Year");
				Console.WriteLine("(2) 2nd Year");
				Console.WriteLine("(3) 3rd Year");
				Console.WriteLine("(4) 4th Year");

				if (int.TryParse(Console.ReadLine(), out int choice) &&
					choice >= 1 && choice <= 4)
					return (YearLevel)choice;

				Console.WriteLine("Invalid choice.");
			}
		}

		static void SaveStudents()
		{
			string json = JsonSerializer.Serialize(students,
				new JsonSerializerOptions { WriteIndented = true });

			File.WriteAllText(FilePaths.StudentsFile, json);
		}

		static void LoadStudents()
		{
			if (File.Exists(FilePaths.StudentsFile))
			{
				string json = File.ReadAllText(FilePaths.StudentsFile);

				if (!string.IsNullOrWhiteSpace(json))
					students = JsonSerializer.Deserialize<List<Student>>(json);
			}
		}
	}
}
