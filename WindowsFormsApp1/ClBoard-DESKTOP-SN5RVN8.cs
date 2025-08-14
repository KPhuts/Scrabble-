using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class ClBoard
    {
        public int Size { get; set; }
        public Cell[,] Grid { get; set; }

        public ClBoard(int Q)  
        {
            Size = Q; // using cells it creates a board

            Grid = new Cell[Size, Size]; // board size is set by the program

            for (int a = 0; a < Size; a++) 
            {
                for (int b = 0; b < Size; b++)
                {
                    Grid[a,b] = new Cell(a,b);
                
                }

            }

        }
    }
}
