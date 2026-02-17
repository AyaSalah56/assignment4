namespace assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();         
            char n;
            do
            {
                Console.WriteLine("menu options:");
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("D - delete a number");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - find a number in the list");
                Console.WriteLine("c - clear the list");
                Console.WriteLine("R - replace number by another");
                Console.WriteLine("Q - Quit");

                Console.WriteLine("enter your choice:");
                n = Convert.ToChar(Console.ReadLine());
                if (n == 'A' || n == 'a')
                {

                    Console.WriteLine("add a number ");
                    int num = Convert.ToInt32(Console.ReadLine());
                    if (list.Count == 0)
                    {
                        list.Add(num);
                    }
                    else
                    {
                        bool flag = false;
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (num == list[i])
                            {
                                Console.WriteLine(" error! dublicated number ");
                                flag = true;
                                break;
                            }
                        }
                        if (flag == false)
                        {
                            list.Add(num);
                        }
                    }
                }
                else if (n == 'd' || n == 'D')
                {
                    if (list.Count == 0)
                    {
                        Console.WriteLine("there is no element to remove");
                    }
                    else
                    {
                        Console.WriteLine(" enter the number that you want to remove ");
                        int numToDel = Convert.ToInt32(Console.ReadLine());
                        bool flag = false;
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (numToDel == list[i])
                            {
                                list.Remove(list[i]);
                                Console.WriteLine($"{numToDel} removed successuflly");
                                flag = true;
                                break;
                            }
                        }
                        if(flag == false) { Console.WriteLine($"{numToDel} doesn't exist"); }
                    }
                }
                else if (n == 'P' || n == 'p')
                {
                    if (list.Count == 0)
                    {
                        Console.WriteLine("the list is empty");
                    }
                    else
                    {
                        Console.Write("[");
                        for (int i = 0; i < list.Count; i++)
                        {
                            Console.Write(list[i]);
                            if (i < list.Count - 1)
                            { Console.Write(" "); }
                        }
                        Console.Write("]");
                    }
                }
                else if (n == 'M' || n == 'm')
                {
                    double sum = 0;
                    if (list.Count > 0)
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            sum += list[i];

                        }
                        double mean = sum / list.Count;
                        Console.WriteLine(mean);
                    }
                    else
                    {
                        Console.WriteLine("Unable to calculate the mean - no data");
                    }
                }
                else if (n == 'S' || n == 's')
                {
                    if (list.Count > 0)
                    {
                        int min = list[0];
                        for (int i = 1; i < list.Count; i++)
                        {
                            if (min > list[i])
                            {
                                min = list[i];
                            }
                        }
                        Console.WriteLine($"The smallest number is {min}");
                    }
                    else
                    {
                        Console.WriteLine("Unable to determine the smallest number - list is empty");
                    }
                }
                else if (n == 'l' || n == 'L')
                {
                    if (list.Count > 0)
                    {
                        int max = list[0];
                        for (int i = 1; i < list.Count; i++)
                        {
                            if (max < list[i])
                            {
                                max = list[i];
                            }
                        }
                        Console.WriteLine($"The largest number is {max}");
                    }
                    else
                    {
                        Console.WriteLine("Unable to determine the largest number - list is empty");

                    }
                }
                else if (n == 'f' || n == 'F')
                {
                    Console.WriteLine("enter a number to find : ");
                    int number = Convert.ToInt32(Console.ReadLine());
                    bool flag = false;
                    for (int i = 0; i < list.Count; i++)
                    {

                        if (number == list[i])
                        {
                            Console.WriteLine($"{list[i]} found in index no : {i}");
                            flag = true;
                            break;
                        }

                    }
                    if (flag == false)
                    {
                        Console.WriteLine("Not Exist");
                    }
                }
                else if (n == 'c' || n == 'C')
                {
                    if (list.Count > 0)
                    {
                        list.Clear();
                        Console.WriteLine("listed cleared");
                    }
                    else
                    {
                        Console.WriteLine("list is empty");
                    }

                }
                else if (n == 'R' || n == 'r')
                {
                    Console.WriteLine("please enter the new number");
                    int newwer = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("please enter the number that you want to replace it");
                    int old = Convert.ToInt32(Console.ReadLine());

                    for (int i = 0; i < list.Count; i++)
                    {
                        if (old == list[i])
                        {
                            list[i] = newwer;
                            Console.WriteLine("Replacement done successfully");
                        }
                    }
                }
                else if (n == 'q' || n == 'Q')
                {
                    Console.WriteLine("Goodbye");
                }
                else
                {
                    Console.WriteLine("Unknown selection, please try again");
                }

            } while (n != 'Q' && n != 'q') ;

        }
    }
}
