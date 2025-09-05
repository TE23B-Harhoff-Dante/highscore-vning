List<string> names = [];
List<string> score = [];

Console.WriteLine("hur många highscores?");
string amount = Console.ReadLine();
int a = 0;
int.TryParse(amount, out a);

for (int i = 0; i < a; i++)
{
    Console.WriteLine("skriv ett namn");
    string people = Console.ReadLine();
    names.Add(people);

    Console.WriteLine("skriv ett highscore");
    string number = Console.ReadLine();
    score.Add(number);
}

for (int i = 0; i < names.Count; i++)
{
    Console.WriteLine( score[i] + ")" + names[i]);
}


Console.ReadLine();