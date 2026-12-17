using Univerdade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");


DisciplineRepository disciplineRepository = new DisciplineRepository();

Discipline discipline = new("TS","teste","teste delete",12);

//disciplineRepository.InsertDiscipline(discipline);

disciplineRepository.DeleteDiscipline("asasas");