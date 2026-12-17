using Univerdade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");


StudentRepository studentRepository = new StudentRepository();

studentRepository.DeleteStudent(789456);