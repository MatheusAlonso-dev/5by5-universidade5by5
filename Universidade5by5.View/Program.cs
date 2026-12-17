using Univerdade5by5.Models;
using Universidade5by5.Repository;

Console.WriteLine("Hello, World!");


Registration registration = new Registration(2005,3,11113);

RegistrationRepository registrationRepository = new();

registrationRepository.InsertRegistration(registration);
