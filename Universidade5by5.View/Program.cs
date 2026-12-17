using Univerdade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");


Phone telbefore = new("111111111113","Celular");
Phone telafter = new("111111111116", "tel update");


PhoneRepository phoneRepository = new PhoneRepository();

phoneRepository.UpdatePhone(11112,telbefore,telafter);
