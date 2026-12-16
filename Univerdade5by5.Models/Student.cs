namespace Univerdade5by5.Models
{
    public class Student
    {
        public int RA { get; set; }
        public string Name { get; set; }
        public string CPF { get; set; }
        public List<Phone> Phones { get; set; } = new List<Phone>();

        public Student(int ra, string name, string cpf)
        {
            RA = ra;
            Name = name;
            CPF = cpf;
        }
    }
}
