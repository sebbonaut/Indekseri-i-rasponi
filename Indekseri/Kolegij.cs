using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Indekseri
{
    internal class Kolegij
    {
        string naziv, sifra;
        Student[][] rezultati;
        public Kolegij(string naziv, string sifra)
        {
            this.naziv = naziv;
            this.sifra = sifra;
            rezultati = new Student[2][];
        }
        public Student[] this[int i]
        {
            get => rezultati[i];
            set => rezultati[i] = value;
        }

        public Student[] this[Index i]
            => rezultati[i];
        public Student[][] this[Range r]
            => rezultati[r];

        public string this[string jmbag]
        {
            get
            {
                foreach (Student[] grupa in rezultati)
                {
                    foreach (Student student in grupa)
                    {
                        if(student.Jmbag == jmbag)
                            return student.ToString();
                    }
                }
                return "Nema podataka o studentu.";
            }
        }
    }
}
