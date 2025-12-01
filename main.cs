public static void Main()
{
	WriteTextWithBorder("Menu:");
	WriteTextWithBorder("");
	WriteTextWithBorder(" ");
	WriteTextWithBorder("Game Over!");
	WriteTextWithBorder("Select level:");
}

private static void WriteTextWithBorder(string text)
{
    
    int innerWidth = text.Length + 2; 
    int totalWidth = innerWidth + 2;  

    Console.WriteLine("+" + new string('-', innerWidth) + "+");
 
    Console.WriteLine("| " + text + " |");

    Console.WriteLine("+" + new string('-', innerWidth) + "+");
}
