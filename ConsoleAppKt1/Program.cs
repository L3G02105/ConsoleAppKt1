class Program
{
    static void Main()
    {
        Console.WriteLine("Запуск приложения...");

        SortArrayTask();
        CollectionTask();
        FileTask();

        Console.WriteLine("Готово!");
        Console.ReadLine();
    }

    static void SortArrayTask()
    {
        Console.WriteLine("Сортировка массива...");

        int[] array = new int[1000000];
        Random rand = new Random();

        for (int i = 0; i < array.Length; i++)
            array[i] = rand.Next();

        Array.Sort(array);
    }

    static void CollectionTask()
    {
        Console.WriteLine("Работа с коллекциями...");

        List<int> list = new List<int>();

        for (int i = 0; i < 500000; i++)
            list.Add(i);

        Dictionary<int, int> dictionary = new Dictionary<int, int>();

        foreach (var num in list)
        {
            if (num % 2 == 0)
                dictionary[num] = num * 2;
        }
    }

    static void FileTask()
    {
        Console.WriteLine("Работа с файлами...");

        string path = "test.txt";

       
        using (StreamWriter writer = new StreamWriter(path))
        {
            for (int i = 0; i < 100000; i++)
                writer.WriteLine($"Строка {i}");
        }

        
        using (StreamReader reader = new StreamReader(path))
        {
            while (reader.ReadLine() != null) { }
        }
    }
}
