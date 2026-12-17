using System;
using System.Collections.Generic;
using System.Text;

namespace Univerdade5by5.Models
{
    public class Discipline
    {
        public string Acronym { get; set; }
        public string Name { get; set; }
        public string Syllabus { get; set; }
        public int Workload { get; set; } = -1;

        public Discipline() { }
        public Discipline(string acronym, string name, string syllabus, int workload) {
            Acronym = acronym;
            Name = name;
            Syllabus = syllabus;
            Workload = workload;
        }
    }
}
