    void PrintMenu()
    {

    string [] options = [" [1] Display the time"," [2] Display the date"," [3] Play TicTacToe"," [4] Display the Time and the date", " [5] Exit" ];


    for(int i = 0; i < options.Length; i++)
        {
            Console.WriteLine(options[i]);

        }
    }

    string[] board = ["-", "-", "-", "-", "-", "-", "-", "-", "-"];
    bool GameOver = false;
    bool validMove = false;  

    void BoardDisplay()
    {
        Console.WriteLine("                                             A  B  C");
        Console.WriteLine($"                                           1 {board[0]}  {board[1]}  {board[2]}");
        Console.WriteLine($"                                           2 {board[3]}  {board[4]}  {board[5]}");
        Console.WriteLine($"                                           3 {board[6]}  {board[7]}  {board[8]}");
        Console.WriteLine("                             Enter Valid Coordinates to place [x]");
        Console.WriteLine("                        You will return to main menu once the game ends");
    }

    int ParseBoy()
    {
        string look = Console.ReadLine();
        int tellme = int.Parse(look);
        return tellme;
    }

    void GameMaster()
    {
        if (!validMove) return;
       if (GameOver) return;
        
         bool boardFull = true;

        for (int i = 0; i < 9; i++)
        {
            if (board[i] == "-")
            {
            boardFull = false;
            break;
            }
        }
            if (boardFull) return;
        
        Random random = new Random();
        int index = random.Next(0, 9);

        while (board[index] != "-")
        {
            index = random.Next(0, 9);
        }
        board[index] = "o";

       
    }
    void UserMoves()
    {
        validMove = false;
    switch (Console.ReadLine().ToUpper())
                {
                    case "1A":
                    if (board[0] != "-")
                        Console.WriteLine("Invalid Input, choose another field");
                    else
                    {
                    board[0] = "x";
                    validMove = true;
                    }
                    break;
                    
                    
                    case "1B":
                      if (board[1] != "-")
                        Console.WriteLine("Invalid Input, choose another field");
                    else
                    {
                    board[1] = "x";
                    validMove = true;
                    }
                    break;
                    
                    case "1C":
                     if (board[2] != "-")
                        Console.WriteLine("Invalid Input, choose another field");
                    else
                    {
                    board[2] = "x";
                    validMove = true;
                    }
                    break;
                    
                    case "2A":
                     if (board[3] != "-")
                        Console.WriteLine("Invalid Input, choose another field");
                    else
                    {
                    board[3] = "x";
                    validMove = true;
                    }
                    break;
                    
                    case "2B":
                      if (board[4] != "-")
                        Console.WriteLine("Invalid Input, choose another field");
                    else
                    {
                    board[4] = "x";
                    validMove = true;
                    }
                    break;
                    
                    case "2C":
                      if (board[5] != "-")
                        Console.WriteLine("Invalid Input, choose another field");
                    else
                    {
                    board[5] = "x";
                    validMove = true;
                    }
                    break;
                    
                    case "3A":
                      if (board[6] != "-")
                        Console.WriteLine("Invalid Input, choose another field");
                    else
                    {
                    board[6] = "x";
                    validMove = true;
                    }
                    break;
                    
                    case "3B":
                      if (board[7] != "-")
                        Console.WriteLine("Invalid Input, choose another field");
                    else
                    {
                    board[7] = "x";
                    validMove = true;
                    }
                    break;
                    
                    case "3C":
                      if (board[8] != "-")
                        Console.WriteLine("Invalid Input, choose another field");
                    else
                    {
                    board[8] = "x";
                    validMove = true;
                    }
                    break;

                    default:
                    Console.WriteLine("Invalid input, please enter a valid input");
                    break;
                }
    }   
    


    GameResult Judge(string[] board)
    {
        if    (board[0] == "x" && board[1] == "x" && board[2] == "x" || board[3] == "x" && board[4] == "x" && board[5] == "x" || board[6] == "x" && board[7] == "x" && board[8] == "x"
            || board[0] == "x" && board[3] == "x" && board[6] == "x" || board[1] == "x" && board[4] == "x" && board[7] == "x" || board[2] == "x" && board[5] == "x" && board[8] == "x"
            || board[0] == "x" && board[4] == "x" && board[8] == "x" || board[2] == "x" && board[4] == "x" && board[6] == "x")
          
            {return GameResult.PlayerW;
            };
      
        if    (board[0] == "o" && board[1] == "o" && board[2] == "o" || board[3] == "o" && board[4] == "o" && board[5] == "o" || board[6] == "o" && board[7] == "o" && board[8] == "o"
            || board[0] == "o" && board[3] == "o" && board[6] == "o" || board[1] == "o" && board[4] == "o" && board[7] == "o" || board[2] == "o" && board[5] == "o" && board[8] == "o"
            || board[0] == "o" && board[4] == "o" && board[8] == "o" || board[2] == "o" && board[4] == "o" && board[6] == "o")
           
            {
                return GameResult.aiW;
            }

        bool boardFull = true;
        for (int i = 0; i < 9; i++)
        {
             if (board[i] == "-")
                {
                    boardFull = false;
                    break;
                }
        }
        if (boardFull)
                
                 return GameResult.Tie;
                  
                     return GameResult.Inprogress;
            
        
    }
    void Yeller()
    {
        
        switch(Judge(board))
    {
            case GameResult.PlayerW:
            Console.WriteLine("Congratulations! You have won.");
            GameOver = true;
            break;

            case GameResult.aiW:
            Console.WriteLine("You have lost.");
            GameOver = true;
            break;

            case GameResult.Tie:
            Console.WriteLine("Tie!");
            GameOver = true;
            break;

    }
        if (GameOver)
    {
        Thread.Sleep(5000);
    }
    }

    while (true)
    
    {

        PrintMenu();

        int Uoptions = ParseBoy();
        DateTime date = DateTime.Now;

        if( Uoptions == 1)
            {
            Console.WriteLine($"                                               The time is: {date:T}");
            Console.WriteLine("                                                [1] Go Back   [2] Exit");
            int Uoptions1 = ParseBoy();
                if ( Uoptions1 == 1)
                    {
                        
                    }
                if (Uoptions1 == 2)
                    {
                        break;
                    }
            }

        
        if( Uoptions == 2)
            {
            Console.WriteLine($"                                               The date is: {date:D}");
            Console.WriteLine("                                                [1] Go Back   [2] Exit");
            int Uoptions2 = ParseBoy();
                if ( Uoptions2 == 1)
                    {
                        
                    }
                if (Uoptions2 == 2)
                    {
                        break;

                    }
            }

        if (Uoptions == 3)
            {
        GameOver = false;
        board = ["-", "-", "-", "-", "-", "-", "-", "-", "-"];
        while (!GameOver)
            {
            
                BoardDisplay();
                UserMoves();
                BoardDisplay();
                GameMaster();
                Yeller();
            
                
              
            
            }
            }
        
        if( Uoptions == 4)
            {
            Console.WriteLine($"                                           The date is: {date:D}");
            Console.WriteLine($"                                               The time is: {date:T}");
            Console.WriteLine("                                                [1] Go Back   [2] Exit");
            int Uoptions4 = ParseBoy();
                if ( Uoptions4 == 1)
                    {
                        
                    }
                if (Uoptions4 == 2)
                    {
                        break;

                    }
            }
    
        if( Uoptions == 5)
        {
            break;
        }

    }


    
enum GameResult
{
    PlayerW, aiW, Tie, Inprogress
}
