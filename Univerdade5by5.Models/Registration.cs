using System;
using System.Collections.Generic;
using System.Text;

namespace Univerdade5by5.Models
{
    public class Registration
    {
        public int Id { get; set; } = -1;
        public int Ano { get; set; } = -1;
        public int Semestre { get; set; } = -1;
        public char Status { get; set; }
        public int FK_Aluno { get; set; } = -1;

        public Registration()
        {

        }
        public Registration(int ano, int semestre, int fk_aluno)
        {
            Ano = ano;
            Semestre = semestre;
            FK_Aluno = fk_aluno;
        }
    }

}
