//// ===== Exercise 1 =====
//Console.Write("Enter your first name: ");
//string First_name = Console.ReadLine();
//Console.Write("Enter your father's name: ");
//string Father_name = Console.ReadLine();
//Console.Write("Enter your last name: ");
//string Last_name = Console.ReadLine();
//Console.WriteLine($"Full name: {First_name} {Father_name} {Last_name}");
//Console.WriteLine("Full name: " + First_name +" " + Father_name +" " + Last_name);
//Console.Write("Full name: ");
//Console.Write(First_name + " ");
//Console.Write(Father_name + " ");
//Console.Write(Last_name + " ");

////// ===== Exercise 2 =====

//Console.Write("Enter your name: ");
//string name = Console.ReadLine();
//Console.Write("Enter your city: ");
//string city = Console.ReadLine();
//Console.WriteLine($"Welcome {name} from {city}!");
//Console.WriteLine($"Have a nice day, {name}");

////// ===== Exercise 3 =====

//Console.Write("Enter first number: ");
//int num1 = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter second number: ");
//int num2 = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine($"{num1} + {num2} = {num1+num2}");
//Console.WriteLine($"{num1} - {num2} = {num1-num2}");

////// ===== Exercise 4 =====

//Console.Write("Enter your age: ");
//int age = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine($"You were born in: {2026-age}");
//Console.WriteLine($"After 10 years you will be: {age+10}");

////// ===== Exercise 5 =====

//Console.Write("Product 1 name: ");
//string Product1 = Console.ReadLine();
//Console.Write("Product 1 price: ");
//double price1 = Convert.ToDouble(Console.ReadLine());
//Console.Write("Product 2 name: ");
//string Product2 = Console.ReadLine();
//Console.Write("Product 2 price: ");
//double price2 = Convert.ToDouble(Console.ReadLine());
//Console.WriteLine($"{Product1}: {price1}");
//Console.WriteLine($"{Product2}: {price2}");
//Console.WriteLine($"Total: {price1+price2}");

////// ===== Exercise 6 =====

//Console.Write("Enter the first letter of your name: ");
//char Initial = Convert.ToChar(Console.ReadLine());
//Console.Write("Do you like programming? (true/false): ");
//bool like_programming = Convert.ToBoolean(Console.ReadLine());
//Console.WriteLine($"Initial: {Initial}");
//Console.WriteLine($"Likes programming: {like_programming}");

////// ===== Exercise 7 =====

Console.Write("Name: ");
string name = Console.ReadLine();
Console.Write("Age: ");
int age = Convert.ToInt32(Console.ReadLine());
Console.Write("Height (m): ");
double height = Convert.ToDouble(Console.ReadLine());
Console.Write("Initial: ");
char initial = Convert.ToChar(Console.ReadLine());
Console.Write("Student? (true/false): ");
bool student = Convert.ToBoolean(Console.ReadLine());
Console.WriteLine("==========================");
Console.WriteLine(" STUDENT CARD");
Console.WriteLine("==========================");
Console.WriteLine($"Name        : {name}");
Console.WriteLine($"Age         : {age}");
Console.WriteLine($"Height      : {height}");
Console.WriteLine($"Initial     : {initial}");
Console.WriteLine($"Student?    : {student}");
Console.WriteLine("==========================");
Console.ReadKey();

