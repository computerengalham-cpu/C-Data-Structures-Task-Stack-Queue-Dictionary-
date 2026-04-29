namespace project1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Student Service Center.
            Dictionary<int, string> students = new Dictionary<int, string>();
            Queue<int> queue = new Queue<int>();
            Stack<int> servedStack = new Stack<int>();
            students.Add(1, "Ahmed");
            students.Add(2, "Sara");
            students.Add(3, "Omar");
            int choice = 0;

            while (choice != 9)
            {
                Console.WriteLine("\n1. Add Student");
                Console.WriteLine("2. Update Student");
                Console.WriteLine("3. Remove Student");
                Console.WriteLine("4. Show All Students");
                Console.WriteLine("5. Join Service Queue");
                Console.WriteLine("6. Serve Next Student");
                Console.WriteLine("7. Undo Last Service");
                Console.WriteLine("8. Show Queue");
                Console.WriteLine("9. Exit");
                Console.WriteLine("choose one of these");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        if (students.ContainsKey(id))
                        {
                            Console.WriteLine("ID already exists!");
                        }
                        else
                        {
                            Console.Write("Enter Name: ");
                            string name = Console.ReadLine();
                            students.Add(id, name);
                        }
                        break;

                    case 2:
                        Console.Write("Enter ID to update: ");
                        id = Convert.ToInt32(Console.ReadLine());

                        if (students.ContainsKey(id))
                        {
                            Console.Write("Enter new name: ");
                            students[id] = Console.ReadLine();
                        }
                        else
                        {
                            Console.WriteLine("Student not found");
                        }
                        break;

                    case 3:
                        Console.Write("Enter ID to remove: ");
                        id = Convert.ToInt32(Console.ReadLine());

                        if (students.ContainsKey(id))
                        {
                            students.Remove(id);
                            Console.WriteLine("Removed");
                        }
                        else
                        {
                            Console.WriteLine("Not found");
                        }
                        break;

                    case 4:
                        foreach (var s in students)
                        {
                            Console.WriteLine($" {s.Key}" + "-> " + $"{s.Value}");
                        }
                        break;

                    case 5:
                        Console.Write("Enter Student ID: ");
                        id = Convert.ToInt32(Console.ReadLine());

                        if (students.ContainsKey(id))
                        {
                            queue.Enqueue(id);
                            Console.WriteLine("Added to queue");
                        }
                        else
                        {
                            Console.WriteLine("Student not found");
                        }
                        break;

                    case 6:
                        if (queue.Count > 0)
                        {
                            int served = queue.Dequeue();
                            servedStack.Push(served);
                            Console.WriteLine($"Serving: {students[served]}");
                        }
                        else
                        {
                            Console.WriteLine("Queue is empty");
                        }
                        break;

                    case 7:
                        if (servedStack.Count > 0)
                        {
                            int undo = servedStack.Pop();
                            queue.Enqueue(undo);
                            Console.WriteLine($"Undo: {students[undo]} returned to queue");
                        }
                        else
                        {
                            Console.WriteLine("Nothing to undo");
                        }
                        break;

                    case 8:
                        foreach (var q in queue)
                        {
                            Console.WriteLine(students[q]);
                        }
                        Console.WriteLine($"Total in queue: {queue.Count}");
                        break;

                    case 9:
                        Console.WriteLine("Goodbye!");
                        break;
                }
            } 
            #endregion
        }
    }
}
