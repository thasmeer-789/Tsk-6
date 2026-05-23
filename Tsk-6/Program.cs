using System;
using Tsk_6;

class program
{
    static void Main()
    {
        Manager result = new Manager();

        while (true)
        {
            Console.WriteLine("1.Add");
            Console.WriteLine("2.View");
            Console.WriteLine("3.Search");
            Console.WriteLine("4.Update");
            Console.WriteLine("5.Delete");
            Console.WriteLine("6.Exit");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:

                    result.AddStudent();

                    break;

                case 2:

                    result.ViewStudent();

                    break;


                case 3:

                    result.Search();

                    break;


                case 4:

                    result.Update();

                    break;


                case 5:

                    result.Delete();

                    break;

                case 6:

                    return;

            }
        }
    }
}