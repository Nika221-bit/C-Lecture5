
//MyFirstMethod();

//void MyFirstMethod()
//{
//    Console.WriteLine("gamarjoba");
//    Console.WriteLine("es chemi pirveli metodia!");
//};


//void Calculator(decimal num1,decimal num2,string nishani)
//{
//    CalculatorInput();

//    if (nishani == "+")
//    {
//        Console.WriteLine(num1 + num2);
//    }
//    else if (nishani == "-")
//    {
//        Console.WriteLine(num1 - num2);
//    }
//    else if (nishani == "*")
//    {
//        Console.WriteLine(num1 * num2);
//    }
//    else if (nishani == "/")
//    {
//        Console.WriteLine(num1 / num2);
//    }
//    else if (nishani == "%")
//    {
//        Console.WriteLine(num1 % num2);
//    }
//    else { Console.WriteLine("arasworad sheiyvanet nishani"); }

//}

//void CalculatorInput()
//{
//    Console.WriteLine("sheiyvane pirveli ricxvi");
//    decimal num1 = decimal.Parse(Console.ReadLine());

//    Console.WriteLine("sheiyvane meore ricxvi");
//    decimal num2 = decimal.Parse(Console.ReadLine());

//    Console.WriteLine("sheiyvane nishani");
//    string nishani = Console.ReadLine();

//    Calculator(num1, num2, nishani);


//}

//CalculatorInput();

void ConcertMethod()
{
    Console.WriteLine("sheiyvanet saxeli da gvari");
    string fullName = Console.ReadLine();

    Console.WriteLine("sheiyvanet tqveni asaki:");
    int age = int.Parse(Console.ReadLine());

    Console.WriteLine("ufrostan ertad xart tu ara?y-yes,n-no");
    string choice = Console.ReadLine();

    bool isWithAdults;

    //CheckWithAdults(choice);

    IsWithAdults(choice);
}

ConcertMethod();
//return;

bool IsWithAdults(string choice)
{
    if (choice == "y")
    {
        Console.WriteLine("ufrostan xar");
        return true;
    }

    return false;

}

//void CheckWithAdults(string choice)
//{
//    bool isWithAdults = false;

//    if(choice == "Y")
//    {
//        Console.WriteLine("ufrostan xar");
//        isWithAdults = true;
//    }
//    else
//    {
//        isWithAdults = false;
//    }
//}