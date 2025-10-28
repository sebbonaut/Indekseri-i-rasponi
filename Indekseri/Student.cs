using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Indekseri
{
    internal class Student
    {
        string jmbag;
        byte[,] bodovi;
        public string Jmbag => jmbag;
        public byte this[int i, int j]
        {
            get => bodovi[i - 1, j - 1];
            set => bodovi[i - 1, j - 1] = value;
        }

        public string this[int i]
        {
            get
            {
                int ukupno = 0;
                for (int j = 0; j < bodovi.GetLength(1); j++)
                    ukupno += bodovi[i - 1, j];

                return $"{jmbag}, DZ{i}: {ukupno} bodova";
            }
        }
        public Student(string jmbag, byte[,] bodovi)
        {
            this.jmbag = jmbag;
            this.bodovi = bodovi;
        }
        public Student(string jmbag) :
            this(jmbag, new byte[3,2])
        { }
        public override string ToString()
        {
            string poruka = $"Podaci za studenta {jmbag}:\n";
            for (int i = 0; i < bodovi.GetLength(0); ++i)
            {
                poruka += $"\tDZ{i + 1}: ";
                for (int j = 0; j < bodovi.GetLength(1); ++j)
                {
                    poruka += $"\t{bodovi[i, j]}";
                }
                poruka += '\n';
            }
            return poruka;
        }
    }
}
