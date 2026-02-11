using Bogus;
using RegsitroEstudiantes.Application.Contracts.Persistence;
using RegsitroEstudiantes.Domain.Entities;
using RegsitroEstudiantes.Domain.Enums;
using RegsitroEstudiantes.Infraestructure.Persistence;



namespace RegistroEstudiantes.Infraestructure.seedData
{
	public static class DataSeeder 
	{
		public static void Seed(AppDbContext context, ISecurityService securityService)
		{
			context.Database.EnsureDeleted();
			context.Database.EnsureCreated();
           

            var instructorFaker = new Faker<Instructor>("es")
				.RuleFor(p => p.FirstName, f => f.Name.FirstName())
				.RuleFor(p => p.LastName, f => f.Name.LastName());

			var instructors = instructorFaker.Generate(5);
			context.instructors.AddRange(instructors);
			context.SaveChanges();

            var courseFaker = new Faker<Course>("es")
				.RuleFor(c => c.Name, f => $"{Capitalize(f.Hacker.IngVerb())} de {Capitalize(f.Hacker.Noun())}")
				.RuleFor(c => c.Credits, 3);

			var allCourses = new List<Course>();

			foreach (var instructor in instructors)
			{
				var coursesForInstructor = courseFaker.Generate(2);
				foreach (var course in coursesForInstructor)
				{
					course.InstructorId = instructor.Id;
				}

				allCourses.AddRange(coursesForInstructor);
			}

			context.Courses.AddRange(allCourses);

			securityService.CreatePasswordHash("123456", out byte[] passwordHash, out byte[] passwordSalt);

			var student = new Student
			{
				FirstName = "Usuario",
				LastName = "Prueba",
				Email = "prueba@gmail.com"
			};

			context.Students.Add(student);
			context.SaveChanges();

			var account = new Account
			{
				Email = "prueba@gmail.com",
				Username = "prueba",
				PasswordHash = passwordHash,
				PasswordSalt = passwordSalt,
				IdReferencia = student.Id,
				TipoCuenta = EnumAccountType.Administrador
			};

			context.Account.Add(account);

			context.SaveChanges();
		}

		private static string Capitalize(string input)
		{
			if (string.IsNullOrEmpty(input))
				return string.Empty;

			return char.ToUpper(input[0]) + input.Substring(1);
		}

        
    }
}