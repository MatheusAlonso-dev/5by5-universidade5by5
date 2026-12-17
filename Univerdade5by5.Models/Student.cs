namespace Univerdade5by5.Models
{
    public class Student
    {
        public int RA { get; set; }
        public string Name { get; set; }
        public string CPF { get; set; }
        public List<Phone> Phones { get; set; } = new List<Phone>();

        //para alterar
        public Student(int ra, string name)
        {
            RA = ra;
            Name = name;
        }

        //pada alterar
        public Student(string cpf, int ra)
        {
            RA = ra;
            CPF = cpf;
        }

        //para cadastrar
        public Student(int ra, string name, string cpf)
        {
            RA = ra;
            Name = name;
            CPF = cpf;
        }

        //para cadastrar
        public Student(int ra, string name, string cpf, List<Phone> phones)
        {
            RA = ra;
            Name = name;
            CPF = cpf;
            foreach (Phone phone in phones) {
                Phones.Add(phone);
            }
        }
    }
}
