using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.Core
{
    public record struct Position
    {
        public int X;
        public int Y; // y = 0 - восьмая горизонталь, y = 7 - первая горизонталь

        public Position(int x, int y)
        {
            X = x;
            Y = y;  
        }

        public Position(string square)
        {
            var pos = Parse(square);
            X = pos.X;
            Y = pos.Y;
        }

        public override string ToString()
        {
            char vertical = (char)('a' + X);
            char horizontal = (char)('8' - Y);

            return $"{vertical}{horizontal}";
        }

        public static Position Parse(string square)
        {
            if (square.Length != 2 ||
                square[0] < 'a' || square[0] > 'h' ||
                square[1] < '1' || square[1] > '8')
            {
                throw new ArgumentException("Некорректная позиция");
            }

            int x = square[0] - 'a';
            int y = '8' - square[1];

            return new Position(x, y);
        }
        
        public bool IsValid =>
            X >= 0 && X < 8 &&
            Y >= 0 && Y < 8;
    }
}
