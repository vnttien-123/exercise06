using System;

class Program
{
    static void PrintAll(string[][][] company)
    {
        for (int g = 0; g < company.Length; g++)
        {
            Console.WriteLine($"Group {g + 1}:");
            foreach (var member in company[g])
                Console.WriteLine($"ID: {member[0]}, Name: {member[1]}, Tasks: {member[2]}");
        }
    }

    static void FindByID(string[][][] company, string id)
    {
        foreach (var group in company)
        {
            foreach (var member in group)
            {
                if (member[0] == id)
                {
                    Console.WriteLine($"Found -> ID: {member[0]}, Name: {member[1]}, Tasks: {member[2]}");
                    return;
                }
            }
        }
        Console.WriteLine("Khong tim thay ID!");
    }

    static void FindMaxTasks(string[][][] company)
    {
        string[] best = null;
        int max = -1;
        foreach (var group in company)
        {
            foreach (var member in group)
            {
                int tasks = int.Parse(member[2]);
                if (tasks > max)
                {
                    max = tasks;
                    best = member;
                }
            }
        }
        Console.WriteLine($"Nguoi lam nhieu nhat: {best[1]} (ID: {best[0]}) voi {best[2]} tasks");
    }

    static void Main()
    {
        // Jagged array: [group][member][info]
        // info = {id, name, tasks}
        string[][][] company = new string[3][][];
        company[0] = new string[5][]; // group 1 có 5 người
        company[1] = new string[3][]; // group 2 có 3 người
        company[2] = new string[6][]; // group 3 có 6 người

        // Khởi tạo dữ liệu mẫu
        company[0][0] = new string[] { "1", "An", "12" };
        company[0][1] = new string[] { "2", "Binh", "8" };
        company[0][2] = new string[] { "3", "Chi", "15" };
        company[0][3] = new string[] { "4", "Dung", "7" };
        company[0][4] = new string[] { "5", "Ha", "10" };

        company[1][0] = new string[] { "6", "Lan", "20" };
        company[1][1] = new string[] { "7", "Minh", "11" };
        company[1][2] = new string[] { "8", "Nga", "9" };

        company[2][0] = new string[] { "9", "Phuc", "5" };
        company[2][1] = new string[] { "10", "Quang", "13" };
        company[2][2] = new string[] { "11", "Son", "18" };
        company[2][3] = new string[] { "12", "Tam", "22" };
        company[2][4] = new string[] { "13", "Uyen", "16" };
        company[2][5] = new string[] { "14", "Vy", "14" };

        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. In danh sach tat ca thanh vien");
            Console.WriteLine("2. Tim thanh vien theo ID");
            Console.WriteLine("3. Thanh vien co so tasks nhieu nhat");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 0) break;
            else if (choice == 1) PrintAll(company);
            else if (choice == 2)
            {
                Console.Write("Nhap ID: ");
                string id = Console.ReadLine();
                FindByID(company, id);
            }
            else if (choice == 3) FindMaxTasks(company);
        }
    }
}
