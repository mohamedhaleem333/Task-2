List<int> numbers = new List<int>();
bool valid = true;
do
{
    Console.WriteLine("P - Print numbers");
    Console.WriteLine("A - Add a number");
    Console.WriteLine("M - Display mean of the numbers");
    Console.WriteLine("S - Display the smallest number");
    Console.WriteLine("L - Display the largest number");
    Console.WriteLine("F - Find a number");
    Console.WriteLine("W - Swap two numbers");
    Console.WriteLine("C - Clear the whole list");
    Console.WriteLine("Q - Quit");
    Console.Write("\nEnter your choice: ");
    char choice = Convert.ToChar(Console.ReadLine().ToUpper());
    if (choice == ' ')
    {
        Console.WriteLine("Invalid choice, please try again.");
        continue;
    }

    switch (choice)
    {
        case 'P':
            if (numbers.Count == 0)
            {
                Console.WriteLine(" [] - list is empty");
            }
            else
            {
                Console.Write("[");
                for (int i = 0; i < numbers.Count; i++)
                {
                    Console.Write(numbers[i]);
                    if (i < numbers.Count - 1)
                    {
                        Console.Write(" ");
                    }
                }
                Console.Write("]");
                Console.WriteLine();
            }
            Console.WriteLine("----------------------------------------------------");
            break;

        case 'A':

            Console.WriteLine("enter a number to add");
            string input = Console.ReadLine();

            if (input.All(char.IsDigit))
            {
                int number = Convert.ToInt32(input);
                if (numbers.Contains(number))
                {
                    Console.WriteLine("The number already exist in list"); // don't add duplicate numbers
                }
                else
                {
                    numbers.Add(number);
                    Console.WriteLine($"Number {number} added to the list.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input, please enter a valid integer.");
            }
            Console.WriteLine("----------------------------------------------------");
            break;

        case 'M':
            if (numbers.Count == 0)
            {
                Console.WriteLine("Unable to calculate the mean - no data");
            }
            else
            {
                double sum = 0;

                for (int i = 0; i < numbers.Count; i++)
                {
                    sum += numbers[i];
                }
                double mean = sum / numbers.Count;
                Console.WriteLine($"The mean is {mean}");
            }
            Console.WriteLine("----------------------------------------------------");
            break;

        case 'S':
            if (numbers.Count == 0)
            {
                Console.WriteLine("Unable to determine smallest number - list is empty");
            }
            else
            {
                int smallest = numbers[0];
                for (int i = 0; i < numbers.Count; i++)
                {
                    if (numbers[i] < smallest)
                    {
                        smallest = numbers[i];
                    }
                }
                Console.WriteLine($"The smallest number is {smallest}");

            }
            Console.WriteLine("----------------------------------------------------");
            break;

        case 'L':
            if (numbers.Count == 0)
            {
                Console.WriteLine("Unable to determine Largest number - list is empty");
            }
            else
            {
                int largest = numbers[0];
                for (int i = 0; i < numbers.Count; i++)
                {
                    if (numbers[i] > largest)
                    {
                        largest = numbers[i];
                    }
                }
                Console.WriteLine($"The largest number is {largest}");

            }
            Console.WriteLine("----------------------------------------------------");
            break;

        case 'F':
            Console.WriteLine("Enter The number to search");
            int searchNumber = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] == searchNumber)
                {
                    Console.WriteLine($"found number in index : {i}");
                    break;
                }
                else if (i == numbers.Count - 1)
                {
                    Console.WriteLine("Number not found in the list");
                }

            }
            Console.WriteLine("----------------------------------------------------");
            break;
        case 'W':// Swap two numbers

            Console.WriteLine("Enter the first number");
            int firstnum = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the second number");
            int secondnum = Convert.ToInt32(Console.ReadLine());
            if (numbers.Contains(firstnum) && numbers.Contains(secondnum))
            {
                int index1 = numbers.IndexOf(firstnum);
                int index2 = numbers.IndexOf(secondnum);

                int temp = numbers[index1];
                numbers[index1] = numbers[index2];
                numbers[index2] = temp;
                Console.WriteLine(" swap successfully ");
            }
            else
            {
                Console.WriteLine("One or both numbers not found in the list");
            }
            Console.WriteLine("----------------------------------------------------");
            break;

        case 'C':
            numbers.Clear();
            Console.WriteLine("list claer success");
            Console.WriteLine("----------------------------------------------------");
            break;


        case 'Q':
            Console.WriteLine("Goodbye");
            valid = false;
            break;

        default:
            Console.WriteLine("invalid selection");
            break;
    }

} while (valid); 