using Arv;
Shape shape;
Console.WriteLine("Kan du ge mig en höjd");
float h = float.Parse(Console.ReadLine());
Console.WriteLine("Kan du ge mig en bredd");
float b = float.Parse(Console.ReadLine());
Console.WriteLine("Välj triangel eller rektangel");
string s = Console.ReadLine();


if (s == "triangel")
{
    shape = new Triangle(b, h);
    Console.WriteLine("Arean är: " + shape.Area());
    Console.WriteLine("Omkretsen är: " + shape.Circumference());
}
else if(s == "rektangel")
{
    shape = new Rectangle(b, h);
    Console.WriteLine("Arean är: " + shape.Area());
    Console.WriteLine("Omkretsen är: " + shape.Circumference());
}
