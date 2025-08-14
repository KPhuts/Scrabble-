using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Cell
    {
        public int RowNumber { get; set; }
        public int ColumnNumber { get; set; }

        public Cell (int rowNumber, int columnNumber) // sets a row and coloumn for each cell
        {
            RowNumber = rowNumber;
            ColumnNumber = columnNumber;
            
        }
    }
}
