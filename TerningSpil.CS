Random rnd = new();
int sider;
int terninger;
while(true)
{
    Console.WriteLine("hvor mange terninger skal slås");
    try{
        terninger = int.Parse(Console.ReadLine() ?? "");
    }
    catch (Exception){
        Console.WriteLine("invalidt input");
        continue;
    }

    if (terninger > 0){
        break;
    }
    Console.WriteLine("invalidt input");
}

while(true)
{
    Console.WriteLine("hvor mange sider skal terningerne have");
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
for (int i = 0 ; i < terninger; i++){
int terning = rnd.Next(1,sider);
Console.WriteLine(terning);
}