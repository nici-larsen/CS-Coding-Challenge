Random rnd = new();
Console.WriteLine("hvow mange sider skal terningen have");
int sider = Console.ReadLine;
int terning = rnd.Next(1,sider);
Console.WriteLine(terning);