using Univerdade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");

var s = new Student(789456, "John Procedure Teste", "12345678901");

StudentRepository studentRepository = new StudentRepository();

studentRepository.InsertStudentProcedure(s);