using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Text.Json;

namespace midermproject_neri
{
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
		public string Course { get; set; }
		public int Year { get; set; }
		public List<Subject> Subjects { get; set; } = new List<Subject>();
	}

	class Program
	{
		static List<Student> students = new List<Student>();
		static string jsonPath = @"A:\VSs\RegistredStudents\Students.json";
		static string txtPath = @"A:\VSs\RegistredStudents\Students.txt";

		static void Main()
		{
			LoadStudents(); // Load saved students when program starts

			bool exit = false;
			while (!exit)
			{
				MainMenu();
				int choice = ChosenProblem();

				switch (choice)
				{
					case 1: RegisterStudent(); break;
					case 2: EnrollSubjects(); break;
					case 3: EnterGrades(); break;
					case 4: ShowGradesByStudent(); break;
					case 5:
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

		static void MainMenu()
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

		static int ChosenProblem()
		{
			while (true)
			{
				Console.Write("Enter your choice (1-5): ");
				if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= 5)
					return choice;

				Console.WriteLine("Invalid choice.");
			}
		}

		static void RegisterStudent()
		{
			Console.Clear();
			Console.WriteLine("===== REGISTER STUDENT =====");

			Student s = new Student
			{
				FirstName = GetName("First Name"),
				MiddleInitial = GetMiddleInitial(),
				LastName = GetName("Last Name"),
				Address = GetAddress(),
				ContactNumber = GetContactNumber(),
				Course = GetCourse(),
				Year = GetYear()
			};

			DateTime birthdate = GetBirthdate(out int age);
			s.Birthdate = birthdate.ToString("MM/dd/yyyy");
			s.Age = age;

			students.Add(s);

			SaveStudents(); // Save JSON and TXT together

			Console.WriteLine("\nStudent Registered Successfully!");
		}

		static void EnrollSubjects()
		{
			if (students.Count == 0) { Console.WriteLine("No students registered."); return; }

			Student student = SelectStudent();
			bool enrolling = true;

			while (enrolling)
			{
				Subject sub = new Subject();

				Console.Write("Enter Subject ID: ");
				sub.SubjectID = Console.ReadLine().ToUpper();

				Console.Write("Enter Subject Name: ");
				sub.SubjectName = Console.ReadLine().ToUpper();

				student.Subjects.Add(sub);

				Console.Write("Enroll another subject? (Y/N): ");
				enrolling = Console.ReadLine().Trim().ToUpper() == "Y";
			}

			SaveStudents(); // Save updated subjects to JSON and TXT
			Console.WriteLine("Subjects enrolled successfully!");
		}

		static void EnterGrades()
		{
			if (students.Count == 0) { Console.WriteLine("No students registered."); return; }

			Student student = SelectStudent();

			if (student.Subjects.Count == 0) { Console.WriteLine("This student has no subjects enrolled."); return; }

			foreach (var sub in student.Subjects)
			{
				double grade;
				while (true)
				{
					Console.Write($"Enter grade for {sub.SubjectName} (1.0 - 5.0): ");
					if (double.TryParse(Console.ReadLine(), out grade) && grade >= 1 && grade <= 5)
					{
						sub.Grade = Math.Round(grade, 2);
						break;
					}
					Console.WriteLine("Invalid grade.");
				}
			}

			SaveStudents(); // Save updated grades
			Console.WriteLine("Grades recorded successfully!");
		}

		static void ShowGradesByStudent()
		{
			if (students.Count == 0) { Console.WriteLine("No students registered."); return; }

			Student student = SelectStudent();

			Console.WriteLine($"\n{student.LastName}, {student.FirstName}");
			Console.WriteLine($"{student.Course} - {student.Year} Year\n");

			if (student.Subjects.Count == 0) { Console.WriteLine("No subjects enrolled yet."); return; }

			foreach (var sub in student.Subjects)
				Console.WriteLine(sub.SubjectName.PadRight(30) + " : " + sub.Grade.ToString("0.00"));
		}

		static Student SelectStudent()
		{
			Console.WriteLine("Select Student:");
			for (int i = 0; i < students.Count; i++)
				Console.WriteLine($"{i + 1}. {students[i].FirstName} {students[i].LastName}");

			while (true)
			{
				Console.Write("Choice: ");
				if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= students.Count)
					return students[choice - 1];

				Console.WriteLine("Invalid selection.");
			}
		}

		static string GetName(string field)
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

		static string GetMiddleInitial()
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

		static string GetAddress()
		{
			Console.Write("Address: ");
			return Console.ReadLine().ToUpper();
		}

		static DateTime GetBirthdate(out int age)
		{
			while (true)
			{
				Console.Write("Birthdate (MM/DD/YYYY): ");
				string input = Console.ReadLine();

				if (DateTime.TryParseExact(input, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthdate))
				{
					DateTime today = DateTime.Today;
					age = today.Year - birthdate.Year;
					if (birthdate > today.AddYears(-age)) age--;
					Console.WriteLine("Age: " + age);
					return birthdate;
				}

				Console.WriteLine("Invalid format.");
			}
		}

		static string GetContactNumber()
		{
			while (true)
			{
				Console.Write("Contact Number (11 digits): ");
				string input = Console.ReadLine();
				if (Regex.IsMatch(input, @"^\d{11}$")) return input;
				Console.WriteLine("Invalid number.");
			}
		}

		static string GetCourse()
		{
			while (true)
			{
				Console.WriteLine("(1) BSIT- INFORMATION TECHNOLOGY || (2) BSME-MECHANICAL ENGINEERING");
				string choice = Console.ReadLine();
				if (choice == "1") return "BSIT";
				if (choice == "2") return "BSME";
				Console.WriteLine("Invalid choice.");
			}
		}

		static int GetYear()
		{
			while (true)
			{
				Console.WriteLine("(1) 1st Year | (2) 2nd Year | (3) 3rd Year | (4) 4th Year");
				string input = Console.ReadLine();
				if (input == "1") return 1;
				if (input == "2") return 2;
				if (input == "3") return 3;
				if (input == "4") return 4;
				Console.WriteLine("Invalid choice.");
			}
		}

		// SAVE JSON + TXT 
		static void SaveStudents()
		{
			// JSON save
			string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
			using (StreamWriter writer = new StreamWriter(jsonPath))
			{
				writer.Write(json);
			}

			//SAVE IN TXT PARA MABASA
			using (StreamWriter txtWriter = new StreamWriter(txtPath))
			{
				foreach (var s in students)
				{
					txtWriter.WriteLine($"STUDENT: {s.FirstName} {s.MiddleInitial} {s.LastName}");
					txtWriter.WriteLine($"Birthdate: {s.Birthdate}");
					txtWriter.WriteLine($"Age: {s.Age}");
					txtWriter.WriteLine($"Address: {s.Address}");
					txtWriter.WriteLine($"Contact #: {s.ContactNumber}");
					txtWriter.WriteLine($"Course: {s.Course}");
					txtWriter.WriteLine($"Year: {s.Year}");
					txtWriter.WriteLine("Subjects:");
					foreach (var sub in s.Subjects)
					{
						txtWriter.WriteLine($"  {sub.SubjectID} - {sub.SubjectName}: {sub.Grade}");
					}
					txtWriter.WriteLine(new string('-', 30));
				}
			}
		}

		//LOAD JSON
		static void LoadStudents()
		{
			if (File.Exists(jsonPath))
			{
				string json = File.ReadAllText(jsonPath);
				if (!string.IsNullOrWhiteSpace(json))
					students = JsonSerializer.Deserialize<List<Student>>(json);
			}
		}
	}
}