

public class Student
{
    public string Name { get; set; }
    public Score Score { get; set; }
    public double AvgScore => (Score.Math + Score.Physic + Score.Chemistry) / 3.0;
}

public class Score
{
    public int Math { get; set; }
    public int Physic { get; set; }
    public int Chemistry { get; set; }
}

public class Program
{
    public static List<Student> GenerateStudents(int count)
    {
        var rand = new Random();
        var list = new List<Student>();

        for (int i = 0; i < count; i++)
        {
            list.Add(new Student
            {
                Name = "Student " + (char)('A' + i),
                Score = new Score
                {
                    Math = rand.Next(5, 11),
                    Physic = rand.Next(5, 11),
                    Chemistry = rand.Next(5, 11)
                }
            });
        }

        return list;
    }

    public static void CustomSort(List<Student> arr)
    {
        int n = arr.Count;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                bool needSwap = false;

                if (arr[j].AvgScore < arr[j + 1].AvgScore)
                {
                    needSwap = true;
                }
                else if (arr[j].AvgScore == arr[j + 1].AvgScore)
                {
                    if (string.Compare(arr[j].Name, arr[j + 1].Name, StringComparison.Ordinal) > 0)
                    {
                        needSwap = true;
                    }
                }

                if (needSwap)
                {
                    var temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }

    public static Student BinarySearchAvg(List<Student> arr, double target)
    {
        int left = 0;
        int right = arr.Count - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;
            double avg = arr[mid].AvgScore;

            if (avg == target)
                return arr[mid];

            if (avg > target)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return null;
    }

    public static void Main(string[] args)
    {
        var students = GenerateStudents(10);

        Console.WriteLine("=== BEFORE SORT ===");
        foreach (var s in students)
            Console.WriteLine($"{s.Name} => {s.AvgScore:F2}");

        CustomSort(students);

        Console.WriteLine("\n=== AFTER SORT ===");
        foreach (var s in students)
            Console.WriteLine($"{s.Name} => {s.AvgScore:F2}");

        var result = BinarySearchAvg(students, 8);

        Console.WriteLine("\n=== SEARCH RESULT (AVG = 8) ===");
        if (result != null)
            Console.WriteLine($"{result.Name} → Avg = {result.AvgScore:F2}");
        else
            Console.WriteLine("NOT FOUND STUDENT HAVE AVG = 8");
    }
}
