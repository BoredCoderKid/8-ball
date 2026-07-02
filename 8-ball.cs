while (true){
    try {
    //random - set up & list
    var answers = new List<string> {"yes", "no", "maybe", "probably", "absolutely", "heck no"};
    Random random = new Random();
    int rndom = random.Next(1, 7);

    string choose_rndm = null;
    
    //Answering
    Console.WriteLine("Welcome to 8-ball! Start questioning now...");
    
    //Delay untin user types something and presses enter
    Console.ReadLine();

    //if chan for choosing which string to answer with
    if (rndom == 1){
        Console.Clear();
        choose_rndm = answers[1];
        Console.WriteLine($"Your answer is... {choose_rndm}");
    };
    if (rndom == 2){
        Console.Clear();
        choose_rndm = answers[2];
        Console.WriteLine($"Your answer is... {choose_rndm}");
    };
    if (rndom == 3){
        Console.Clear();
        choose_rndm = answers[3];
        Console.WriteLine($"Your answer is... {choose_rndm}");
    };
    if (rndom == 4){
        Console.Clear();
        choose_rndm = answers[4];
        Console.WriteLine($"Your answer is... {choose_rndm}");
    };
    if (rndom == 5){
        Console.Clear();
        choose_rndm = answers[5];
        Console.WriteLine($"Your answer is... {choose_rndm}");
    };
    if (rndom == 6){
        Console.Clear();
        choose_rndm = answers[6];
        Console.WriteLine($"Your answer is... {choose_rndm}");
    };
    }
    //error catching
    catch (Exception ex){
        Console.WriteLine($"Error: {ex}");
    }
    finally {
        Console.WriteLine("Retryed.");
    };
};//end of while statement