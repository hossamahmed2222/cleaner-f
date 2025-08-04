// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
int s = 25;
int l = 35;
Console.WriteLine($"how many small carpets do you like to clean");

int smallcarpet = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"how many large carpets do you like to clean");

int largecarpet = Convert.ToInt32(Console.ReadLine());

int totalwithouttax = (s * smallcarpet) + (l * largecarpet);
double tax = totalwithouttax * .066  +totalwithouttax;

Console.WriteLine($"the total price is {tax}");
Console.WriteLine($"this offer is valid for 30 day ");
Console.WriteLine("Hello, World!");
