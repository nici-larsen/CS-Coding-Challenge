Random rnd = new();
int sider;
while(true)
{
    Console.WriteLine("hvor mange sider skal terningen have");
    try{
        sider = int.Parse(Console.ReadLine() ?? "");
    }
    catch (Exception){
        Console.WriteLine("invalidt input");
        continue;
    }

    if (sider > 0){
        break;
    }
    Console.WriteLine("invalidt input");
}
int terning = rnd.Next(1,sider);
Console.WriteLine(terning);