Random rnd = new();
int sider = 6;
int terninger = 5;
int rounds = 3;
int players;
int draws = 0;
int winner = 0;
int wait = 1000;
int winnerScore;
int winnerWinScore = 0;
int[] drawID = new int[draws];

while(true)
{
    Console.WriteLine("hvor mange spillere skal der være");
    try{
        players = int.Parse(Console.ReadLine() ?? "");
    }
    catch (Exception){
        Console.WriteLine("invalidt input");
        continue;
    }

    if (players > 0){
        if (players == 1)
        {
            Console.WriteLine("lmao no friends");
            System.Threading.Thread.Sleep(wait);
        }
        break;
    }
    Console.WriteLine("invalidt input");
}

string[] player = new string[players];
int[] winScore = new int[players];

 for(int i = 0; i < players; i++)
    {
        Console.WriteLine($"input navn for spiller {i}");
        player[i] = Console.ReadLine() ?? "";

    }
for (int round = 0; round < rounds; round++)
{
    int[] score = new int[players];
    
    winnerScore = 0;
   
    for(int i = 0; i < players; i++)
    {
        Console.WriteLine($"{player[i]}:");
        for(int j = 0; j < terninger; j++)
        {
            int terning = rnd.Next(1,sider+1);
            Console.WriteLine(terning);
            System.Threading.Thread.Sleep(wait/2);
            score[i] += terning;

        }
        Console.WriteLine($"score:{score[i]}");
        System.Threading.Thread.Sleep(wait);
    }
    for(int i = 0; i < players; i++)
    {
    
        if (score[i] > winnerScore)
        {
            winnerScore = score[i];
            winner = i;
        }
    }
    for(int i = 0; i < players; i++)
    {
        if(score[i] == winnerScore)
        {
            draws += 1;
        }
    }
    drawID = new int[draws];
    draws = 0;

    for(int i = 0; i < players; i++)
    {
        if(score[i] == winnerScore)
        {
            drawID[draws] = i;
            draws += 1; 
        }
    }
    
    tieBreaker();

    Console.WriteLine($"round{round}");
    Console.WriteLine($"winning score:{winnerScore}");
    Console.WriteLine($"fra: {player[winner]}");
    winScore[winner] += 1;
    System.Threading.Thread.Sleep(wait*4);
}
for(int i = 0; i < players; i++)
{

    if (winScore[i] > winnerWinScore)
    {
        winnerWinScore = winScore[i];
        winner = i;

    }
    
}
for(int i = 0; i < players; i++)
{
    if(winScore[i] == winnerWinScore)
    {
        draws += 1;
    }
}
drawID = new int[draws];
draws = 0;

for(int i = 0; i < players; i++)
{
    if(winScore[i] == winnerWinScore)
    {
        drawID[draws] = i;
        draws += 1; 
    }
}
Console.WriteLine($"{player[winner]} wins it all");

void tieBreaker()
{
    while(draws > 1)
    {
        for(int i = 0; i < draws; i++)
        {
            Console.WriteLine($"{player[drawID[i]]}");
            System.Threading.Thread.Sleep(wait/2);
        }
        Console.WriteLine($"står uafgjort med:{winnerScore}");
        System.Threading.Thread.Sleep(wait);
        Console.WriteLine("starter tie breaker");
        System.Threading.Thread.Sleep(wait);
        
        int[] score = new int[draws];
    
        winnerScore = 0;
        int draw = draws;
        draws = 0;
        for (int i = 0; i < draw; i++)
        
        {
            Console.WriteLine($"{player[drawID[i]]}:");
            for(int j = 0; j < terninger; j++)
            {
                int terning = rnd.Next(1,sider+1);
                Console.WriteLine(terning);
                System.Threading.Thread.Sleep(wait/2);
                score[i] += terning;
            }
        Console.WriteLine($"score:{score[i]}");
        System.Threading.Thread.Sleep(wait);
        }
        for(int i = 0; i < draw; i++)
        {
    
            if (score[i] > winnerScore)
            {
                winnerScore = score[i];
                winner = i;
            }
        }
        for(int i = 0; i < draw; i++)
        {
            if (score[i] == winnerScore)
            {
                draws += 1;
            }
        }
    }
    draws = 0;
}