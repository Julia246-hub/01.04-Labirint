using System;
using System.Threading;

class Program
{
    // Определение делегата (шаблона) для события выхода за границы
    public delegate void OutOfBoundsHandler(int eventX, int eventY);
    // Событие, которое срабатывает при попытке пройти сквозь стену края экрана
    public event OutOfBoundsHandler OnOutOfBounds;

    static void Main(string[] args)
    {
        Program action = new Program();

        // Подписка на событие: что делать, если игрок уперся в край экрана
        action.OnOutOfBounds += (errX, errY) =>
        {
            Console.SetCursorPosition(0, 0); // Прыгаем в начало строки
            Console.ForegroundColor = ConsoleColor.Red; // Красим текст в красный
            Console.Write($"!!! ВЫХОД ЗА ГРАНИЦЫ !!! Координаты: X:{errX}, Y:{errY}  ");
            Console.ResetColor();
            Thread.Sleep(500); // Короткая пауза, чтобы игрок успел заметить надпись
        };

        // Флаги доступности движения (true — путь свободен)
        bool up = true, left = true, right = true, down = true;
        // Начальные координаты игрока (звездочки)
        int x = 15, y = 15;

        while (true)
        {
            Console.Clear(); // Очистка экрана перед каждым кадром (может вызывать мерцание)

            // Отрисовка стен и одновременная проверка столкновений
            action.Draw(x, y, ref up, ref left, ref right, ref down);

            // Проверка границ окна консоли (чтобы не выйти за пределы 80x24)
            if (x >= 78) right = false;
            if (x <= 1) left = false;
            if (y <= 1) up = false;
            if (y >= 23) down = false;

            // Рисуем игрока
            Console.SetCursorPosition(x, y);
            Console.Write("*");

            // Считываем нажатую клавишу без отображения её в консоли
            ConsoleKey key = Console.ReadKey(true).Key;

            // Если игрок жмет стрелку, но уперся в край — вызываем событие (Event)
            if (key == ConsoleKey.UpArrow && y <= 1) action.OnOutOfBounds?.Invoke(x, y);
            if (key == ConsoleKey.DownArrow && y >= 23) action.OnOutOfBounds?.Invoke(x, y);
            if (key == ConsoleKey.LeftArrow && x <= 1) action.OnOutOfBounds?.Invoke(x, y);
            if (key == ConsoleKey.RightArrow && x >= 78) action.OnOutOfBounds?.Invoke(x, y);

            // Обработка перемещения
            switch (key)
            {
                case ConsoleKey.UpArrow: if (up) y--; break;
                case ConsoleKey.DownArrow: if (down) y++; break;
                case ConsoleKey.LeftArrow: if (left) x--; break;
                case ConsoleKey.RightArrow: if (right) x++; break;
                case ConsoleKey.Escape: return; // Выход из программы по ESC
            }

            // Сброс флагов перед следующим циклом (по умолчанию идти можно везде)
            up = true; left = true; right = true; down = true;
        }
    }

    // Метод для отрисовки горизонтальной стены и проверки коллизии (столкновения)
    void DrawHLine(int x, int y, int from, int to, int yLine, ref bool up, ref bool down)
    {
        for (int i = from; i <= to; i++)
        {
            // Если игрок находится прямо над или под стеной — блокируем движение
            if ((y - yLine == -1) && (x >= from) && (x <= to)) down = false;
            if ((y - yLine == 1) && (x >= from) && (x <= to)) up = false;

            Console.SetCursorPosition(i, yLine);
            Console.Write("#");
        }
    }

    // Метод для отрисовки вертикальной стены и проверки коллизии
    void DrawVLine(int x, int y, int from, int to, int xLine, ref bool left, ref bool right)
    {
        for (int i = from; i <= to; i++)
        {
            // Если игрок находится прямо слева или справа от стены — блокируем движение
            if ((x - xLine == -1) && (y >= from) && (y <= to)) right = false;
            if ((x - xLine == 1) && (y >= from) && (y <= to)) left = false;

            Console.SetCursorPosition(xLine, i);
            Console.Write("#");
        }
    }

    // Метод отрисовки всей карты уровня
    void Draw(int x, int y, ref bool up, ref bool left, ref bool right, ref bool down)
    {
        // Рисуем набор стен, передавая координаты игрока для расчета препятствий
        DrawHLine(x, y, 10, 30, 5, ref up, ref down);
        DrawVLine(x, y, 5, 10, 30, ref left, ref right);
        DrawHLine(x, y, 30, 43, 10, ref up, ref down);
        DrawVLine(x, y, 5, 10, 40, ref left, ref right);
        DrawHLine(x, y, 40, 45, 5, ref up, ref down);
        DrawVLine(x, y, 5, 16, 45, ref left, ref right);
        DrawVLine(x, y, 18, 20, 45, ref left, ref right);
        DrawHLine(x, y, 10, 45, 20, ref up, ref down);
        DrawVLine(x, y, 5, 15, 10, ref left, ref right);
        DrawVLine(x, y, 17, 20, 10, ref left, ref right);
    }
}

