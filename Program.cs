//void SayHEllo() => Console.WriteLine("Hello");
//void SayHello(){
//Console.WriteLine("Hello");
//}
//SayHello();
//Console.Write("your name? ");
//string name = Console.ReadLine();
//Console.Write("your language?(rus, ger, eng) ");
//string lan = Console.ReadLine();
//void SayHelloRu() => Console.WriteLine($"Привет, {name}");
//void SayHelloGe() => Console.WriteLine($"Guten tag, {name}");
//void SayHelloEn() => Console.WriteLine($"Hello, {name}");

//switch (lan)
//{
//    case "rus":
//        SayHelloRu(); break;
//    case "ger":
//        SayHelloGe();break;
//    case "eng":
//        SayHelloEn();break;
//    default: Console.WriteLine("Error"); break;        

//}
//void Game()
//{
//    string MyGame = "GTA V";
//    Console.WriteLine(MyGame);
//}
//Game();
//void Print(string message)
//{
//    Console.WriteLine(message);
//}
//Print("Hello");
//void Sum(int x, int y)
//{
//    Console.WriteLine(x + y);
//}
//Sum(2, 4);
//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());
//Sum(x, y);
//void PrintPerson(string PersonName = "Unknow", int age = 7, string uni = "Volgy")
//{
//    Console.WriteLine($"name - {PersonName}, age - {age}, yni - {uni}");
//}
//string name = Console.ReadLine();
//string vyz = Console.ReadLine();
//int age = int.Parse(Console.ReadLine());
//PrintPerson(name, age, vyz);

//string GetMessage()
//{
//    return "Hello";
//}
//int GetNum() => 4;
//Console.WriteLine(GetMessage());
//var res = GetMessage();
//Console.WriteLine(res);
//int Sum(int a, int b) => a + b;
//Console.WriteLine(Sum(4, 5));

//Console.WriteLine("Your age: ");
//int num = int.Parse(Console.ReadLine());

//void CheckValue(int num)
//{
//    if (num < 0)
//    {
//        Console.WriteLine("Num < 0");
//        return; //выводит из метода
//    }
//    else
//    {
//        Console.WriteLine("num > 0");
//    }
//}
//CheckValue(num);

//Random random = new Random();
//int num = random.Next(1, 100);
//Console.WriteLine(num);

void Welcome()
{
    Console.WriteLine("Hello!");
}
void Goodbb()
{
    Console.WriteLine("Goodbye dude!");
}
string Getweathers()
{
    string[] weathers = ["Sunny", "Foggy", "Rainy", "Snowy"];
    Random random = new Random();
    int index = random.Next(weathers.Length);
    return weathers[index];
}
Welcome();
Console.WriteLine($"Weather is {Getweathers()}");
Goodbb();

int Factorial(int n)
{
    if (n == 1) return 1;
    return n * Factorial(n - 1);
}
Console.WriteLine(Factorial(5));