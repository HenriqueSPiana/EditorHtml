using System;
using System.Net.NetworkInformation;

namespace EditorHtml
{


    public static class Menu
    {
        public static void Show()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.Gray;
            DrawScreen();
            WriteOptions();

            var option = short.Parse(Console.ReadLine()!);
            HandleMenuOption(option);
        }



        public static void HandleMenuOption(short option)
        {
            string teste = @"teste<strong>testando</strong>";

            switch (option)
            {
                case 1: Editor.Show(); break;
                case 2: Viewer.Show(teste); break;
                case 0:
                    {
                        Console.Clear();
                        Environment.Exit(0);
                        break;
                    }
                default: Show(); break;
            }
        }

        public static void DrawScreen()
        {
            DrawTopDown();
            Drawside();
            DrawTopDown();

        }

        public static void DrawTopDown()
        {
            Console.Write("+");
            for (int i = 0; i <= 30; i++)
            {
                Console.Write("-");
            }
            Console.Write("+");
        }

        public static void Drawside()
        {
            Console.Write("\n");
            for (int i = 0; i <= 10; i++)
            {
                Console.Write("|");
                for (int j = 0; j <= 30; j++)
                {
                    Console.Write(" ");
                }
                Console.Write("|");
                Console.Write("\n");

            }
        }







        public static void WriteOptions()
        {
            Console.SetCursorPosition(3, 2);
            Console.WriteLine("EDITOR HTML");
            Console.SetCursorPosition(3, 3);
            Console.WriteLine("=========================");
            Console.SetCursorPosition(3, 4);
            Console.WriteLine("SELECIONE UMA OPÇÃO ABAIXO");
            Console.SetCursorPosition(3, 5);
            Console.WriteLine("=========================");
            Console.SetCursorPosition(3, 6);
            Console.WriteLine("1 - NOVO ARQUIVO ");
            Console.SetCursorPosition(3, 7);
            Console.WriteLine("2 - ABRIR ");
            Console.SetCursorPosition(3, 9);
            Console.WriteLine("0 - SAIR ");
            Console.SetCursorPosition(3, 10);
            Console.WriteLine("OPÇÃO: ");

        }


    }
}