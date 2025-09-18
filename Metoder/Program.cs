Title("Kapitel 1");
Window(); 
Intro();
Divider();
int t = GimmeNum();

Console.WriteLine(t);

Console.ReadLine(); 

static int GimmeNum()
{
    int result = Random.Shared.Next(10) + Random.Shared.Next(10);

    return result;
}

static void Title(string text)
{
    Console.WriteLine("==================================");
    Console.WriteLine("----------------------------------");
    Console.WriteLine(text);
    Console.WriteLine("----------------------------------");
}

static void Intro()
{
    Console.WriteLine("Det var en gång för länge sedan...");
}
void Divider()
{

    Console.WriteLine("""· · ─ ·✶· ─ · ·""");

}
void Window()
{
    Console.WriteLine("""
             _.-;;-._
      '-..-'|   ||   |
      '-..-'|_.-;;-._|
      '-..-'|   ||   |
      '-..-'|_.-''-._|
""");
}