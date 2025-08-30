using Microsoft.EntityFrameworkCore;
namespace EFcore1
{
class Program
    {
         public static async Task Main(string[] args)
        {
            SQLitePCL.Batteries.Init();

            using (var context = new ITIDbContext())
            {
              context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
                Console.WriteLine("Database created successfully!");
            }

            var contextForOperations = new ITIDbContext();
            var crudService = new CRUDService(contextForOperations);

            try
            { 
                var department = new Department { Name = "Computer Science" };
                await crudService.AddDepartment(department);

                var student = new Student
                {
                    FName = "John",
                    LName = "Doe",
                    Address = "123 Main St",
                    Age = 20,
                    Dep_Id = 1
                };
                await crudService.AddStudent(student);

              
                var students = await crudService.GetAllStudents();
                Console.WriteLine("All Students:");
                foreach (var s in students)
                {
                    Console.WriteLine($"ID: {s.ID}, Name: {s.FName} {s.LName}");
                }

              
                student.FName = "Jane";
                await crudService.UpdateStudent(student);
                Console.WriteLine("Student updated successfully!");

             
                await crudService.DeleteStudent(1);
                Console.WriteLine("Student deleted successfully!");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

