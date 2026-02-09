using System;
using System.Collections.Generic;


partial class Program
{
    static int friendship;
    static bool gameRunning;
    static string playerName = string.Empty;
    static Queue<string>? scriptedInputs = null;
    static Random rng = new Random();


    enum LionMood
    {
        Aloof,
        Playful,
        Irritable,
        Chill
    }

    static void Main(string[] args)
    {
        // simple arg parsing: --name <name> --choices "1,2,3"
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--name" && i + 1 < args.Length)
            {
                playerName = args[i + 1];
                i++;
            }
            else if (args[i] == "--choices" && i + 1 < args.Length)
            {
                var parts = args[i + 1].Split(',', StringSplitOptions.RemoveEmptyEntries);
                scriptedInputs = new Queue<string>(parts);
                i++;
            }
        }

        StartGame();
    }


    static void StartGame()
    {
        Console.Clear();
        friendship = 0;
        gameRunning = true;

        Console.Clear();
        Console.WriteLine("Welcome to the lion Interaction Simulator\n");
        if (string.IsNullOrWhiteSpace(playerName))
        {
            Console.WriteLine("Enter your name: ");
            playerName = Console.ReadLine() ?? string.Empty;
        }


        Console.WriteLine($"\nYou step into a clearing. A lion lounges under the stars.");
        Console.WriteLine($"He eyes you lazily. \"So... {playerName},\" he says. \"Impress me.\"");


        while (gameRunning)
        {
            LionMood currentMood = GetRandomMood();
            ShowMood(currentMood);
            ShowOptions();
            string choice;
            if (scriptedInputs is { Count: > 0 })
            {
                choice = scriptedInputs.Dequeue();
                Console.WriteLine(choice);
            }
            else
            {
                choice = Console.ReadLine() ?? string.Empty;
            }
            HandleChoice(choice, currentMood);
            CheckEnding();
        }
    }


    static LionMood GetRandomMood()
    {
        return (LionMood)rng.Next(0, 4);
    }


static void ShowMood(LionMood mood)
{
    Console.WriteLine("\n--- Lion's Mood ---");
    switch (mood)
    {
        case LionMood.Aloof:
            Console.WriteLine("The lion looks bored and unimpressed.");
            break;
        case LionMood.Playful:
            Console.WriteLine("The lion smirks, clearly in the mood to tease.");
            break;
        case LionMood.Irritable:
            Console.WriteLine("The lion's tail flicks aggressively. He seems on edge.");
            break;
        case LionMood.Chill:
            Console.WriteLine("The lion gazes at the stars, unusually relaxed.");
            break;
    }
}


static void ShowOptions()
{
    Console.WriteLine("\nWhat do you do?");
    Console.WriteLine("1. Stare at the lion");
    Console.WriteLine("2. Walk up and talk to the lion");
    Console.WriteLine("3. Try to pet the lion");
    Console.WriteLine("4. Bring food");
    Console.WriteLine("5. Bring a goat as food");
    Console.WriteLine("6. Flirt with the lion");
    Console.WriteLine("7. Sneak up on the lion");
    Console.Write("Choose (1-7): ");
}


static void HandleChoice(string choice, LionMood mood)
{
    Console.WriteLine();


    int moodModifier = GetMoodModifier(mood);


    switch (choice)
    {
        case "1":
            Console.WriteLine($"\"Enjoying the view?\" the lion says dryly.");
            friendship += mood == LionMood.Playful ? 5 : 0;
            break;


        case "2":
            Console.WriteLine($"\"Confidence suits you, {playerName},\" the lion says.");
            friendship += 10 + moodModifier;
            break;


        case "3":
            death("You reach out. The lion reminds you why this was a terrible idea.");
            return;


        case "4":
            Console.WriteLine("\"Food is acceptable,\" the lion admits.");
            friendship += 10 + moodModifier;
            break;


        case "5":
            Console.WriteLine($"The lion recoils in horror. Goat?! You are immediately eaten.");
            return;


        case "6":
            Console.WriteLine($"The lion laughs softly, \"Careful, {playerName}. I flirt back.\"");
            friendship += 10 + (mood == LionMood.Playful ? 5 : 0);
            break;


        case "7":
            Console.WriteLine("The lion jumps, then scoffs.");
            Console.WriteLine("\"I meant to do that,\" he says.");
            friendship -= mood == LionMood.Irritable ? 10 : 5;
            break;
    }

    Console.WriteLine($"Friendship Level: {friendship}");
}

static int GetMoodModifier(LionMood mood)
{
    switch (mood)
    {
        case LionMood.Playful:
            return 5;
        case LionMood.Irritable:
            return -5;
        default:
            return 0;
    }
}


static void death(string message)
{
    Console.WriteLine(message);
    Console.WriteLine("\n You have died.");
    RestartPrompt();
}


    static void RestartPrompt()
    {
        Console.Write("\nRestart? (yes/no): ");
        string input = (Console.ReadLine() ?? string.Empty).ToLowerInvariant();

        if (input == "yes")
        {
            StartGame();
        }
        else
        {
            gameRunning = false;
            Console.WriteLine("The lion watches you leave. Judging.");
        }
    }

static void CheckEnding()
{
    if (friendship >= 30)
    {
        Console.WriteLine("\nEnding Unlocked!");
        Console.WriteLine($"The lion sighs. \"Fine, {playerName}. You can stay.\"");
        Console.WriteLine("You lie beneath the stars, surrounded by his pride.");
        gameRunning = false;
    }

    if (friendship <= -20)
    {
        death("The lion growls. \"I warned you.\"");
    }
  }
}

