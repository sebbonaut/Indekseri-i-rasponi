using Indekseri;

Student A = new("0123456789");
Console.WriteLine(A);

byte[,] bod =
{
    {2,3},
    {5,1},
    {4,7}
};
Student B = new("1324353679", bod);
Console.WriteLine(B);

Console.WriteLine(B[3,1]);
A[1, 2] = 5;
Console.WriteLine(A);
Console.WriteLine(B[2]);

Kolegij Analiza = new("Analiza", "001");
Analiza[0] = new[] {A, B};
Analiza[1] =
[
    new Student("1234567489", 
                new byte[,] {{1,2},{3,4},{1,2}}),
    new Student("1234567422",
                new byte[,] {{5,5},{3,4},{4,2}}),
    new Student("1234567423",
                new byte[,] {{1,2},{0,1},{3,5}})
];

/* Console.WriteLine("Unesite jmbag studenta:");
var jmbag = Console.ReadLine();
if(jmbag != null)
    Console.WriteLine(Analiza[jmbag]); */
Console.WriteLine("------------------------");
// Console.WriteLine(Analiza[1][1][1,2]);
/* try
{
    Console.WriteLine(Analiza[1][1][1, 5]);
} catch (IndexOutOfRangeException e)
{
    Console.WriteLine(e.Message);
} */

int[] niz = { 9, 1, 6, 5, 3 };
Index i = ^2;
Console.WriteLine(niz[i]);
i = 2;
Console.WriteLine(niz[i]);
Range r = 1..4;
Ispis(niz[r]);
Ispis(niz[1..]);
Ispis(niz[..4]);
Ispis(niz[^2..]);


/* foreach(Student student in Analiza[^1])
{
    Console.WriteLine(student);
} */

/* Analiza[1] = new[] {A, B};
Index a = 1;
Analiza[a] = new[] {A, B}; */

Range raspon = 0..1;
foreach (Student[] grupa in Analiza[raspon])
{
    foreach (Student student in grupa)
    {
        Console.WriteLine(student);
    }
}

static void Ispis(int[] niz)
{
    foreach (int br in niz)
    {
        Console.Write(br + " ");
    }
    Console.WriteLine();
}