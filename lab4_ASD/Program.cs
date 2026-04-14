using System;
using System.Globalization;

namespace LabDoublyLinkedListMenu
{
    // ВУЗОЛ ДЛЯ ЦІЛИХ ЧИСЕЛ
    class IntNode
    {
        public int Data;
        public IntNode Next;
        public IntNode Prev;

        public IntNode(int data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }


    // ДВОЗВ'ЯЗНИЙ СПИСОК ДЛЯ ЦІЛИХ
    class IntDoublyLinkedList
    {
        private IntNode head;
        private IntNode tail;

        public void AddLast(int data)
        {
            IntNode newNode = new IntNode(data);

            if (head == null)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
        }

        public void Clear()
        {
            head = null;
            tail = null;
        }

        public bool DeleteByKey(int key)
        {
            IntNode node = Search(key);
            if (node == null)
                return false;

            DeleteNode(node);
            return true;
        }

        public IntNode Search(int key)
        {
            IntNode current = head;

            while (current != null)
            {
                if (current.Data == key)
                    return current;

                current = current.Next;
            }

            return null;
        }

        public void Print()
        {
            if (head == null)
            {
                Console.WriteLine("Список порожній.");
                return;
            }

            IntNode current = head;
            while (current != null)
            {
                Console.Write(current.Data + " ");
                current = current.Next;
            }
            Console.WriteLine();
        }

        public bool DeleteFirstEvenOnOddPosition()
        {
            IntNode current = head;
            int position = 1;

            while (current != null)
            {
                if (position % 2 != 0 && current.Data % 2 == 0)
                {
                    DeleteNode(current);
                    return true;
                }

                current = current.Next;
                position++;
            }

            return false;
        }

        private void DeleteNode(IntNode node)
        {
            if (node == null) return;

            if (node == head && node == tail)
            {
                head = null;
                tail = null;
            }
            else if (node == head)
            {
                head = head.Next;
                if (head != null)
                    head.Prev = null;
            }
            else if (node == tail)
            {
                tail = tail.Prev;
                if (tail != null)
                    tail.Next = null;
            }
            else
            {
                node.Prev.Next = node.Next;
                node.Next.Prev = node.Prev;
            }
        }
    }

    // ВУЗОЛ ДЛЯ ДІЙСНИХ ЧИСЕЛ

    class DoubleNode
    {
        public double Data;
        public DoubleNode Next;
        public DoubleNode Prev;

        public DoubleNode(double data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }

    // ДВОЗВ'ЯЗНИЙ СПИСОК ДЛЯ ДІЙСНИХ

    class DoubleDoublyLinkedList
    {
        private DoubleNode head;
        private DoubleNode tail;

        public void AddLast(double data)
        {
            DoubleNode newNode = new DoubleNode(data);

            if (head == null)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
        }

        public void Clear()
        {
            head = null;
            tail = null;
        }

        public bool DeleteByKey(double key)
        {
            DoubleNode node = Search(key);
            if (node == null)
                return false;

            DeleteNode(node);
            return true;
        }

        public DoubleNode Search(double key)
        {
            DoubleNode current = head;

            while (current != null)
            {
                if (Math.Abs(current.Data - key) < 0.000001)
                    return current;

                current = current.Next;
            }

            return null;
        }

        public void Print()
        {
            if (head == null)
            {
                Console.WriteLine("Список порожній.");
                return;
            }

            DoubleNode current = head;
            while (current != null)
            {
                Console.Write(current.Data.ToString("0.0", CultureInfo.InvariantCulture) + " ");
                current = current.Next;
            }
            Console.WriteLine();
        }

        public void DeleteAfterNegative()
        {
            DoubleNode current = head;

            while (current != null)
            {
                if (current.Data < 0 && current.Next != null)
                {
                    DoubleNode nodeToDelete = current.Next;
                    DoubleNode nextAfterDeleted = nodeToDelete.Next;

                    DeleteNode(nodeToDelete);
                    current = nextAfterDeleted;
                }
                else
                {
                    current = current.Next;
                }
            }
        }

        private void DeleteNode(DoubleNode node)
        {
            if (node == null) return;

            if (node == head && node == tail)
            {
                head = null;
                tail = null;
            }
            else if (node == head)
            {
                head = head.Next;
                if (head != null)
                    head.Prev = null;
            }
            else if (node == tail)
            {
                tail = tail.Prev;
                if (tail != null)
                    tail.Next = null;
            }
            else
            {
                node.Prev.Next = node.Next;
                node.Next.Prev = node.Prev;
            }
        }
    }

    class Program
    {
        static Random random = new Random();

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            IntDoublyLinkedList intList = new IntDoublyLinkedList();
            DoubleDoublyLinkedList doubleList = new DoubleDoublyLinkedList();

            GenerateRandomIntList(intList);
            GenerateRandomDoubleList(doubleList);

            Console.WriteLine("Згенеровано випадкові списки.");
            Console.WriteLine();

            while (true)
            {
                ShowMenu();
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть ціле число: ");
                        if (int.TryParse(Console.ReadLine(), out int intToAdd))
                        {
                            intList.AddLast(intToAdd);
                            Console.WriteLine("Елемент додано.");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: введено некоректне ціле число.");
                        }
                        break;

                    case "2":
                        Console.Write("Введіть ціле число для видалення: ");
                        if (int.TryParse(Console.ReadLine(), out int intToDelete))
                        {
                            Console.WriteLine(intList.DeleteByKey(intToDelete)
                                ? "Елемент видалено."
                                : "Елемент не знайдено.");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: введено некоректне ціле число.");
                        }
                        break;

                    case "3":
                        Console.Write("Введіть ціле число для пошуку: ");
                        if (int.TryParse(Console.ReadLine(), out int intToSearch))
                        {
                            Console.WriteLine(intList.Search(intToSearch) != null
                                ? "Елемент знайдено."
                                : "Елемент не знайдено.");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: введено некоректне ціле число.");
                        }
                        break;

                    case "4":
                        Console.WriteLine("Список цілих чисел:");
                        intList.Print();
                        break;

                    case "5":
                        Console.WriteLine("Список до виконання завдання:");
                        intList.Print();

                        bool deleted = intList.DeleteFirstEvenOnOddPosition();

                        Console.WriteLine(deleted
                            ? "Перший парний елемент на непарній позиції видалено."
                            : "Такий елемент не знайдено.");

                        Console.WriteLine("Список після виконання завдання:");
                        intList.Print();
                        break;

                    case "6":
                        Console.Write("Введіть дійсне число: ");
                        if (TryReadDouble(out double doubleToAdd))
                        {
                            doubleList.AddLast(doubleToAdd);
                            Console.WriteLine("Елемент додано.");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: введено некоректне дійсне число.");
                        }
                        break;

                    case "7":
                        Console.Write("Введіть дійсне число для видалення: ");
                        if (TryReadDouble(out double doubleToDelete))
                        {
                            Console.WriteLine(doubleList.DeleteByKey(doubleToDelete)
                                ? "Елемент видалено."
                                : "Елемент не знайдено.");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: введено некоректне дійсне число.");
                        }
                        break;

                    case "8":
                        Console.Write("Введіть дійсне число для пошуку: ");
                        if (TryReadDouble(out double doubleToSearch))
                        {
                            Console.WriteLine(doubleList.Search(doubleToSearch) != null
                                ? "Елемент знайдено."
                                : "Елемент не знайдено.");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: введено некоректне дійсне число.");
                        }
                        break;

                    case "9":
                        Console.WriteLine("Список дійсних чисел:");
                        doubleList.Print();
                        break;

                    case "10":
                        Console.WriteLine("Список до виконання завдання:");
                        doubleList.Print();

                        doubleList.DeleteAfterNegative();

                        Console.WriteLine("Видалено елемент після кожного від’ємного.");
                        Console.WriteLine("Список після виконання завдання:");
                        doubleList.Print();
                        break;

                    case "11":
                        GenerateRandomIntList(intList);
                        Console.WriteLine("Новий випадковий список цілих чисел згенеровано.");
                        Console.Write("Новий список: ");
                        intList.Print();
                        break;

                    case "12":
                        GenerateRandomDoubleList(doubleList);
                        Console.WriteLine("Новий випадковий список дійсних чисел згенеровано.");
                        Console.Write("Новий список: ");
                        doubleList.Print();
                        break;

                    case "0":
                        Console.WriteLine("Програма завершена.");
                        return;

                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("Меню:");
            Console.WriteLine("1. Додати елемент до списку (цілі)");
            Console.WriteLine("2. Видалити елемент зі списку (цілі)");
            Console.WriteLine("3. Знайти елемент у списку (цілі)");
            Console.WriteLine("4. Вивести список (цілі)");
            Console.WriteLine("5. Завдання 1: Видалити перший парний елемент на непарній позиції");
            Console.WriteLine("6. Додати елемент до списку (дійсні)");
            Console.WriteLine("7. Видалити елемент зі списку (дійсні)");
            Console.WriteLine("8. Знайти елемент у списку (дійсні)");
            Console.WriteLine("9. Вивести список (дійсні)");
            Console.WriteLine("10. Завдання 2: Видалити елемент після кожного від’ємного");
            Console.WriteLine("11. Згенерувати новий випадковий список (цілі)");
            Console.WriteLine("12. Згенерувати новий випадковий список (дійсні)");
            Console.WriteLine("0. Вихід");
        }

        static bool TryReadDouble(out double value)
        {
            string input = Console.ReadLine()?.Trim().Replace(',', '.');
            return double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        static void GenerateRandomIntList(IntDoublyLinkedList list)
        {
            list.Clear();

            int size = random.Next(6, 10);
            int[] values = new int[size];

            for (int i = 0; i < size; i++)
            {
                values[i] = random.Next(-20, 21);
            }

            bool hasNeededElement = false;
            for (int i = 0; i < size; i += 2)
            {
                if (values[i] % 2 == 0)
                {
                    hasNeededElement = true;
                    break;
                }
            }

            if (!hasNeededElement)
            {
                values[0] = random.Next(-10, 11) * 2;
            }

            for (int i = 0; i < size; i++)
            {
                list.AddLast(values[i]);
            }
        }

        static void GenerateRandomDoubleList(DoubleDoublyLinkedList list)
        {
            list.Clear();

            int size = random.Next(6, 10);
            double[] values = new double[size];

            for (int i = 0; i < size; i++)
            {
                values[i] = Math.Round(random.NextDouble() * 20 - 10, 1);
            }

            bool hasNegativeWithNext = false;
            for (int i = 0; i < size - 1; i++)
            {
                if (values[i] < 0)
                {
                    hasNegativeWithNext = true;
                    break;
                }
            }

            if (!hasNegativeWithNext)
            {
                values[0] = -Math.Round(random.NextDouble() * 9 + 1, 1);
            }

            for (int i = 0; i < size; i++)
            {
                list.AddLast(values[i]);
            }
        }
    }
}