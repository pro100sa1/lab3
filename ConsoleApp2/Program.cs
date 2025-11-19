//Console.WriteLine("Ededi daxil et");
//var a = int.Parse(Console.ReadLine());

//if  (a * a > 50)
//Console.WriteLine("boyuk eded");
// else  Console.WriteLine("kicik eded");

//using System.Runtime.Intrinsics.X86;

#region
//Console.WriteLine("1-7 qeder eded daxil edin");
//var a = int.Parse(Console.ReadLine());

//var monday =  (a == 1);
//var tuesday =  (a == 2);
//var wednesday = (a == 3);
//var thursday = (a == 4);
//var friday = (a == 5);
//var Saturday = (a == 6);
//var Sunday = (a == 7);

//if ( monday)
//{
//    Console.WriteLine("Monday");
//}
//else if (tuesday)

//{
//    Console.WriteLine("Tuesday");
//}
//else if (wednesday)
//{
//    Console.WriteLine("Wednesday");
//}
//else if (thursday)
//{
//    Console.WriteLine("Thursday");
//}
//else if (friday)
//{
//    Console.WriteLine("Friday");
//}
//else if (Saturday)
//{
//    Console.WriteLine("Saturday");
//}
//else if (Sunday)
//{
//    Console.WriteLine("Sunday");
//}
//else Console.WriteLine("sevh reqemdir");

#endregion

//#region task 1 
//Console.WriteLine("ededi daxil et");
//var age = int.Parse(Console.ReadLine());
//if (age <= 12) 
//Console.WriteLine("child");
//else if (age <= 19)
//Console.WriteLine("teenager");
//else if (age <= 50) 
//Console.WriteLine("adult");
//else if (age >= 50) 
//Console.WriteLine("senior");
//else
//    Console.WriteLine("duzgun eded qeyd olunmayib");

//#endregion

#region task 2 

//Console.WriteLine("write down the celcius number");
//var temperature = int.Parse(Console.ReadLine());

//if (temperature < 0)
//    Console.WriteLine("freezing");
//else if ((temperature>0) && (temperature<=15))
//    Console.WriteLine("cold");
//else if ((temperature >= 16) && (temperature <= 25))
//Console.WriteLine("moderate");
//else if (temperature>=25)
//    Console.WriteLine("hot");

#endregion

//#region task 3 

//Console.WriteLine("birinci ededi daxil et");
//var a = int.Parse(Console.ReadLine());
//Console.WriteLine("bolunen ededi daxil et");
//var b = int.Parse(Console.ReadLine());

//if (a % b == 0) Console.WriteLine("eded bolunur");

//else Console.WriteLine("eded bolunmur");

//#endregion

//#region task 4 
//Console.WriteLine("parolu yaz");
//var eded = int.Parse(Console.ReadLine());
//int length = eded.length


//if (eded < 6) Console.WriteLine("weak");
//if ((eded >= 6) && (eded <= 10)) Console.WriteLine("medium");
//if (eded > 10) Console.WriteLine("medium");
//        #endregion 

#region task 8
//Console.WriteLine("write down x variable");
//var x = int.Parse(Console.ReadLine());
//Console.WriteLine("write down y variable");
//var y = int.Parse(Console.ReadLine());

//if (x > 0 && y > 0) Console.WriteLine("quadrant 1");
//if ((x < 0) && (y > 0)) Console.WriteLine("quadrant 2");
//if ((x < 0) && (y < 0)) Console.WriteLine("quadrant 3");
//if ((x > 0) && (y < 0)) Console.WriteLine("quadrant 4");
#endregion;


//Console.WriteLine("birinci reqemi daxil et");
//var a = int.Parse(Console.ReadLine());
//Console.WriteLine("ikinci reqemi daxil et");
//var b = int.Parse(Console.ReadLine());
//Console.WriteLine("ucuncu reqemei daxil et");
//var c = int.Parse(Console.ReadLine());

//if (a > b && b > c) Console.WriteLine($"{ a}{ b}{ c}");

//if (a < b && b < c) Console.WriteLine($"{c}{b}{a}");

//if(a < b && b > c && c>a) Console.WriteLine($"{b}{c}{a}");

//if (a < b && b > c && c < a) Console.WriteLine($"{b}{a}{c}");

//if (a > b && b < c && c > a) Console.WriteLine($"{c}{a}{b}");

#region
//Console.WriteLine("Enter an age");
//var age = int.Parse(Console.ReadLine());
//Console.Write("is weekend:");
//var isweekend = bool.Parse(Console.ReadLine());

//if (age > 0 && age <= 3) Console.WriteLine("Free");

//else if (age >= 4 && age <= 12)
//{ if (isweekend)
//        Console.WriteLine("4");
//    else
//        Console.WriteLine("12");
//}
//else if (age >= 13 && age <= 64) 
//{
//    if (isweekend)
//        Console.WriteLine("15");
//    else
//        Console.WriteLine("10");
//}
#endregion
//Console.Write("Birinci ədədi daxil et: ");
//int a = int.Parse(Console.ReadLine());

//Console.Write("İkinci ədədi daxil et: ");
//int b = int.Parse(Console.ReadLine());

//Console.Write("Üçüncü ədədi daxil et: ");
//int c = int.Parse(Console.ReadLine());

//var isp1 = a * a + b * b == c * c;
//var isp2 = b * b + c * c==c*c;
//var isp3 = c * c + a * a == b*b;


//Console.WriteLine("ededi daxil et");
//int eded = int.Parse(Console.ReadLine());

//for (int i = 1 ;  i <= 1000; i++)

//{

//    if (i%3 ==0 && i%7==0)
//    { Console.WriteLine(i);
//    }

//}


//Console.WriteLine("reqemi daxil et");

//int reqem = int.Parse(Console.ReadLine());

//for (int i = 1; i <= 1000; i++)
//{
//    int kvadrat = (i * i);
//    Console.WriteLine($"{i} ededin kvadratı: {kvadrat}");
//}


using System;
using System.ComponentModel.Design;
using System.Data.SqlTypes;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.SymbolStore;
using System.Runtime.InteropServices;
using System.Text;

//Console.WriteLine("1ci reqemi yaz");
//int eded1 = int.Parse(Console.ReadLine());
//Console.WriteLine("2ci reqemi yaz");
//int eded2 = int.Parse(Console.ReadLine());
//int sum = 0;
//if (eded1 > eded2)
//{
//    int temp = eded1;
//    eded1 = eded2;
//    eded2 = temp;

//}
//for (int i = eded1; i <= eded2; i++)
//{
//    sum = i;

//    Console.WriteLine($"{eded1} ile {eded2} arasindaki ededlerin cemi : {sum}");
//        }


//int sum = 0;
//int number;

//Console.WriteLine("ededleri daxil et(dayandirmaq ucun sifir yaz:");

//while (true)

//{ number = int.Parse(Console.ReadLine());

//    if (number == 0) { 
//        Console.WriteLine("ededler dayandi");
//    break;

//}


// sum += number;

//    Console.WriteLine($"(ededlerin cemi: {sum}");
//}

#region task 1 
//Console.WriteLine("ededi daxil et");
//int number = int.Parse(Console.ReadLine());

//if (number % 2 == 0) 
//Console.WriteLine("cut ededdir");

//    else
//    Console.WriteLine("tek ededdir");


#endregion

#region task 2 
//Console.WriteLine("1ci ededi daxil et");
//int number1 = int.Parse(Console.ReadLine());
//Console.WriteLine("2 ci ededi daxil et");
//int number2 = int.Parse(Console.ReadLine());

//if (number1 > number2) Console.WriteLine($"boyuk eded:{number1}");
//if (number2 > number1) Console.WriteLine($"boyuk eded:{number2}");
#endregion

#region task 3 
//Console.WriteLine("ededi yaz");
//int a = int.Parse(Console.ReadLine());

//if (a > 0)
//    Console.WriteLine("musbet ededdir");

//else if (a < 0)
//    Console.WriteLine("menfi ededdir");

//else
//    Console.WriteLine("sifirdir");
#endregion;

#region task 4 
//Console.WriteLine("ededi daxil et");



//for (int number = 0; number < 10; number++)

//{
//    Console.WriteLine(number);

//}
#endregion
#region task 5
//Console.WriteLine("ededi qeyd et");
//int number = int.Parse(Console.ReadLine());
//int cem = 0;
//for (int i=0; i<20; i++)
//{
//    (cem) += (i);

//    Console.WriteLine($"ededlerin cemi:{cem}");

//}

#endregion

#region task 6

//Console.WriteLine("birinci ededi daxil edin");
//int number = int.Parse(Console.ReadLine());

//for (int i = 0; i < 10; i++)

//{
//    int vurma = number * i;
//    Console.WriteLine($"{number}*{i} = {vurma}");

//}
#endregion

#region task 7 

//Console.WriteLine("ededi daxil edin");
//int eded = int.Parse(Console.ReadLine());
//int say = 0;

//if (eded < 0)
//{
//    eded = -eded;
//}

//else if (eded == 0) 
//{
//    say = 1;
//} 


//    while (eded>0)
//        {
//    eded = eded / 10;
//    say++;
//    }
//Console.WriteLine($"ededlerin bu {say} beraberdir");

#endregion

#region task 8 

//Console.Write("ededi daxil edin");
//int n = int.Parse(Console.ReadLine());
//int[] a = new int[n];

//for (int i = 0; i < a.Length; i++)
//{
//    a[i] = int.Parse(Console.ReadLine());
//    ;
//}

//for (int i = 0; i < a.Length; i++)
//{
//    if (a[i] > 0)
//    {
//        Console.WriteLine(a[i] * a[i]);
//    }

//    else Console.WriteLine(a[i] * a[i] * a[i]);

//}
#endregion

#region task 1 

//int[] ededler = [3, 8, 5, 12, 7, 6];

//int say = 0;

//for (int i = 0; i < ededler.Length; i++)



//    if (ededler[i] % 2 == 0)
//    {
//        say++;

//        Console.WriteLine("cut ededlerdir");
//    }

//    else Console.WriteLine("tek ededlerdir");

//Console.WriteLine($"massivdeki cut ededlerin sayi {say}");
#endregion

#region Task 2 

//int[] ededler = [1, 2, 3, 4, 5, 6];
//int say = 0;

//for (int i = 0; i < ededler.Length; i++)

//    if (ededler[i] % 2 == 1)
//    { say++;
//        Console.WriteLine($"massivdeki tek ededlerin sayi {say}"); }

//    else Console.WriteLine($"cut ededlerdir");

#endregion

#region task 5

//int[] ededler = [-3, -5, -1, 0, 2, 8, -7];
//int sum = 0;

//for (int i = 0; i < ededler.Length; i++)

//{
//    sum += ededler[i];
//}
//double orta = (double)sum / ededler.Length;

//Console.WriteLine($"orta ededin qiymeti {orta}");
#endregion

/*Console.WriteLine("ededi daxil et");
int M = int.Parse(Console.ReadLine());
Console.WriteLine("2ci ededi daxil et");
int N = int.Parse(Console.ReadLine());

int tam = M / N;

int qaliq = M % N;

int tamsonreqem = Math.Abs(tam % 10);
int kesrBirinci = Math.Abs((qaliq * 10) / N);


Console.WriteLine($"tam ededin sonuncu reqemi {tamsonreqem}");
Console.WriteLine($"kesr ededin birinci reqemi {kesrBirinci}");

*/

//Console.WriteLine("Choose number between 1-7");
//int weekday = int.Parse(Console.ReadLine());

//if (weekday == 1) Console.WriteLine("Today is monday");

//else if (weekday == 2) Console.WriteLine("Today is tuesday");

//else if (weekday == 3) Console.WriteLine("Today is wednesday");

//else if (weekday == 4) Console.WriteLine("Today is thursday");

//else if (weekday == 5) Console.WriteLine("Today is friday");

//else if (weekday == 6) Console.WriteLine("Today is saturday");

//else if (weekday == 7) Console.WriteLine("Today is sunday");

//else Console.WriteLine("wrong input"); 


//int number = int.Parse(Console.ReadLine());
//int sum = 1;
//for (int i = 1; i <= 10; i++)

//{
//    sum += i;
//}

//Console.WriteLine($"sum number is {sum} ");

//int i = 1;
//int sum = 0;

//while (i <= 10)

//{
//    sum += i;
//    i++;
//}

//Console.WriteLine($"sum number is {sum}");

//int[] a = { 5, 8, 3, 12, 6 };
//int max = a[0];

//for (int i = 1; i < a.Length; i++)

//    if (a[i] > max)
//    {
//        max = a[i];
//    }


//Console.WriteLine($"en boyuk massiv eded {max}");

//Console.WriteLine("sozu daxil edin");
//string word = (Console.ReadLine().ToLower());
//int count = 0;
//for (int i = 0; i < word.Length; i++)

//    if (word[i] == 'a' || word[i] == 'b' || word[i] == 'i' || word[i] == 'o' || word[i] == 'u')
//    {
//        count++;
//    }

//Console.WriteLine($"saitlerin sayi {count}");


//Console.WriteLine("sozu daxil edin");
//string word = Console.ReadLine().ToLower();
//string wovels = "aieou";
//int count = 0;

//for (int i = 0; i < word.Length; i++)
//   {
//    if

//        (wovels.Contains(word[i]))
//        {
//            count++;
//        }

//    }   
//Console.WriteLine($"saitlerin sayi {count}"); 

//Console.WriteLine("sozu daxil et");
//string word = Console.ReadLine();
//string reverse = " ";

//for (int i = word.Length - 1; i >= 0; i--) 

//{
//    reverse += word[i];
//}

//Console.WriteLine($"sozun tersi {reverse}");

//Console.WriteLine("birinci ededi daxil et");
//int number = int.Parse(Console.ReadLine());
//int vurma = 1;
//int tmp = number;
//for (int i = 1; i <= 10; i++)
//{
//    number = (tmp * i);

//    Console.WriteLine($"{tmp} * {i} = {number}");  
//}

//Console.WriteLine("axtarilacagi adi daxil et ");
//string input = Console.ReadLine();
//List<string> names = new List<string>()

//{ "Hdrezka", "Kinopoisk", "Netflix", "kinogo" };


//if (names.Contains(input))
//{
//    Console.WriteLine("tapildi");
//}
//else
//{
//    Console.WriteLine("tapilmadi");
//}

int[] a = { 1, 2, 2, 3, 4, 4, 5 }; 
