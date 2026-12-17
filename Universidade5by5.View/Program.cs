using Univerdade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");


Phone tel = new("111111111116","tel update");

List<Phone> listaTelefone = new List<Phone>();

listaTelefone.Add(tel);

PhoneRepository phoneRepository = new PhoneRepository();

phoneRepository.DeletePhone(11112,listaTelefone);
