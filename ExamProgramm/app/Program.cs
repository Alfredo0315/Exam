try
{

    int n = 9;
    Console.Write("Укажите первую точку:");
    int v0= Convert.ToInt32(Console.ReadLine());

    Console.Write("Укажите вторую точку:");
    int point2 = Convert.ToInt32(Console.ReadLine());
    


    if(v0 < 1 || v0 > 9 && point2<1|| point2 > 9)
    {
        Console.WriteLine("Ошибка! Некорректные данные");
    }

}
catch (Exception ex)
{

}