/* Assignement 7.2.1
Implement shell sort on an unsorted array of numbers. Take the array input from user.
*/
namespace Assignment_7._2._1;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(" --- Shell Sort Implementation --- ");
        Console.WriteLine("Enter the number of elements in the array:");
        int n = Convert.ToInt32(Console.ReadLine());
        int[] arr = new int[n];

        arr = TakeUserIntArray(n);

        ShellSort(arr);

        Console.WriteLine("Sorted array:");
        foreach (var item in arr)
        {
            Console.Write(item + " ");
        }
    }
    
    /// <summary>
    /// Sorts an array using the Shell Sort algorithm. The algorithm starts by sorting elements far apart from each other and progressively reducing the gap between elements to be compared. This allows for the efficient movement of elements towards their correct positions, leading to a more sorted array with each pass.
    /// </summary>
    /// <param name="arr"></param>
    static void ShellSort(int[] arr) // Shell Sort implementation, 
    {
        int n = arr.Length;

        // Start with a big gap, then reduce the gap
        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            // Do a gapped insertion sort for this gap size. The first gap elements arr[0..gap-1] are already in gapped order
            for (int i = gap; i < n; i++)
            {
                // add arr[i] to the elements that have been gap sorted
                // save arr[i] in temp and make a hole at position i

                int temp = arr[i];
                int j;

                // Shift earlier gap-sorted elements up until the correct location for arr[i] is found
                for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                {
                    arr[j] = arr[j - gap];
                }

                // Put temp (the original arr[i]) in its correct location
                arr[j] = temp;
            }
        }
    }

    private static int[] TakeUserIntArray(int length) // Prompts the user to enter a series of integers separated by spaces, parses them, and returns the resulting array.
    {
        while (true)
        {
            Console.Write($"Enter {length} integers separated by space: ");
            string? input = Console.ReadLine();
            if (input != null)
            {
                string[] parts = input.Split(' ');
                if (parts.Length != length)
                {
                    Console.WriteLine($"Please enter exactly {length} integers.");
                    continue;
                }
                int[] nums = new int[length];
                bool allValid = true;
                for (int i = 0; i < length; i++)
                {
                    if (int.TryParse(parts[i].Trim(), out int num))
                    {
                        nums[i] = num;
                    }
                    else
                    {
                        Console.WriteLine($"Invalid integer: {parts[i]}");
                        allValid = false;
                        break;
                    }
                }
                if (allValid)
                {
                    Console.WriteLine($"You entered: [{string.Join(", ", nums)}]");
                    return nums;
                }
            }
            else
            {
                Console.WriteLine("No input provided.");
            }
        }
    }
}