using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using System.Xml.Schema;
using HtmlAgilityPack;
using NHunspell;
using static System.Net.WebRequestMethods;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace WindowsFormsApp1
{
    public partial class FmBoard : Form
    {
        static ClBoard myboard = new ClBoard(15);
        public Button[,] btnGrid = new Button[myboard.Size,myboard.Size];
        int Round = 0;
        static public int player1Score;
        static public int player2Score;
        static public int player3Score;
        static public int player4Score;
        public String Stile;
        public Stack<char> bag = new Stack<char>();
        public Stack<string> Roundtiles = new Stack<String>();

        public FmBoard()
        {
            InitializeComponent();
            lbTryAgain.Hide();
            CreateBoard();
            GbPlayer1.Text = FmPlay.Player1;
            GbPlayer2.Text = FmPlay.Player2;
            GbPlayer3.Text = FmPlay.Player3;
            GbPlayer4.Text = FmPlay.Player4;
            if (FmPlay.vGameTimer == 0 )
            {
                GameTimer.Enabled = false;
                lbGameTimer.Hide();
            }
            else
            {
                GameTimer.Interval = 1000 * 60 * FmPlay.vGameTimer;
                GameTimer.Start();
            }
            if (FmPlay.vRoundTimer == 0)
            {
                RoundTimer.Enabled = false;
                lbRoundTimer.Hide();
            }
            else
            {
                RoundTimer.Interval = 1000 * FmPlay.vRoundTimer;
                RoundTimer.Start();
            }
            Seconds.Interval = 1000;
            Seconds.Start();


            if (FmPlay.NoOfPlayers == 3) // shows all 3 palyers if 3 players are selected
            {
                GbPlayer4.Hide();

            }
            else if (FmPlay.NoOfPlayers == 2) // shows all 4 palyers if 4 players are selected
            {
                GbPlayer4.Hide();
                GbPlayer3.Hide();
            }

           List<char> raw_tiles = new List<char> // list of all the characters 
           {
                'A', 'A', 'A', 'A', 'A', 'A', 'A', 'A', 'A', 'B', 'B', 'C', 'C', 'D', 'D', 'D', 'D', 'E', 'E', 'E', 'E', 'E', 'E', 'E', 'E', 'E', 'E', 'E', 'E',
                'F', 'F', 'G', 'G', 'G', 'H', 'H', 'I', 'I', 'I', 'I', 'I', 'I', 'I', 'I', 'I', 'J', 'K', 'L', 'L', 'L', 'L', 'M', 'M', 'N', 'N', 'N', 'N', 'N', 'N',
                'O', 'O', 'O', 'O', 'O', 'O', 'O', 'O', 'P', 'P', 'Q', 'R', 'R', 'R', 'R', 'R', 'R', 'S', 'S', 'S', 'S', 'T', 'T', 'T', 'T', 'T', 'T', 'U', 'U', 'U', 'U',
                'V', 'V', 'W', 'W', 'X', 'Y', 'Y', 'Z', '0', '0' 
           };
            
            List<char> tiles = new List<char>();
            Random rand = new Random();
            while (raw_tiles.Count > 0)
            {
                int i = rand.Next(raw_tiles.Count);
                tiles.Add(raw_tiles[i]);
                raw_tiles.RemoveAt(i);
            }
            string textREpresentation = String.Empty;
            foreach (char chara in tiles)
            {
                textREpresentation += chara + " ";
            }

            foreach (char chara in tiles)
            {
                bag.Push(chara);
            }
            IntialTiles();
            turnsetter();
        }

        private bool OnlineWordchecker (string SearchWord) // looks up the word and a checks if there a a result of the oxford dictionary
        {
            bool correct = false;
            try
            {
                string word = SearchWord.ToLower();
                string SearchUrl = "https://www.oed.com/search/dictionary/?scope=Entries&q=" + word;
                string url = SearchUrl;
                var http = new HttpClient();
                var html = http.GetStringAsync(url).Result; // needs fixing soon
                var htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(html);
                var search = htmlDocument.DocumentNode.SelectSingleNode("//div[@class='resultsSetItem']");
                if (search == null)
                {
                    correct = false;
                }
                else
                {
                    correct = true;
                }

            }
            catch
            {
                correct = false;
            }

            return correct;
        }
        private string definitions(String SearchWord) // looks the the word given and then return the definition found on the oxford dictionary
        {
            var text = string.Empty;
            string word = SearchWord.ToLower();
            string SearchUrl = "https://www.oed.com/search/dictionary/?scope=Entries&q=" + word;
            string url = SearchUrl;
            var http = new HttpClient();
            var html = http.GetStringAsync(url).Result;
            var htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(html);
            var search = htmlDocument.DocumentNode.SelectNodes("//div[@class=\"snippet\"]");
            text = (word + " Definitions: ");
            foreach (var node in search)
            {
                text += ("\n" + node.InnerText.Trim());
            }
            string newtext = text.Replace("&#39;", "'");
            return newtext;
        }
        int Number1;
        int Number2;
        string verticalword;
        string horizontalword;

        private void BtEndRound_Click(object sender, EventArgs e) // runs the end round function
        {
            EndRound();
        }

        private int lettervalue(char letter) // uses arrays to decide the value of the letter, returns an int
        {
            int number = 0;
            letter = char.ToUpper(letter);
            char[] onePoint = { 'A', 'E', 'I', 'O', 'U', 'L', 'N', 'S', 'T', 'R' };
            char[] twoPoints = { 'D', 'G' };
            char[] threePoints = { 'B', 'C', 'M', 'P' };
            char[] fourPoints = { 'F', 'H', 'V', 'W', 'Y' };
            char[] fivePoints = { 'K' };
            char[] eightPoints = { 'J', 'X' };
            char[] tenPoints = { 'Q', 'Z' };

            if (onePoint.Contains(letter))
            {
                number = 1;
            }
            else if (twoPoints.Contains(letter))
            {
                number = 2;
            }
            else if (threePoints.Contains(letter))
            {
                number = 3;
            }
            else if (fourPoints.Contains(letter))
            {
                number = 4;
            }
            else if (fivePoints.Contains(letter))
            {
                number = 5;
            }
            else if (eightPoints.Contains(letter))
            {
                number = 8;
            }
            else if (tenPoints.Contains(letter))
            {
                number = 10;
            }
            return number;


        }

        private void roundcalulator(int num1) // gives each player a score depending on whos turn it was on
        {
            int turn = Round % FmPlay.NoOfPlayers;
            if (turn == 0)
            {
                player1Score = player1Score + num1;
                LbScore1.Text = "Score: " + player1Score;
                foreach (var button in GbPlayer1.Controls.OfType<Button>())
                {
                    if (button.Text == string.Empty)
                    {
                        button.Text = Convert.ToString(bag.Pop());
                    }

                }

            }
            else if (turn == 1)
            {
                player2Score = player2Score + num1;
                LbScore2.Text = "Score: " + player2Score;
                foreach (var button in GbPlayer2.Controls.OfType<Button>())
                {
                    if (button.Text == string.Empty)
                    {
                        button.Text = Convert.ToString(bag.Pop());
                    }

                }
            }
            else if (turn == 2)
            {
                player3Score = player3Score + num1;
                LbScore3.Text = "Score: " + player3Score;
                foreach (var button in GbPlayer3.Controls.OfType<Button>())
                {
                    if (button.Text == string.Empty)
                    {
                        button.Text = Convert.ToString(bag.Pop());
                    }

                }
            }
            else if (turn == 3)
            {
                player4Score = player4Score + num1;
                LbScore4.Text = "Score: " + player4Score;
                foreach (var button in GbPlayer4.Controls.OfType<Button>())
                {
                    if (button.Text == string.Empty)
                    {
                        button.Text = Convert.ToString(bag.Pop());
                    }

                }
            }
            Round++;
        }
        private void turnsetter() // sets the turn each player has. uses mod so it would never need to count 
        {
            int turn = Round % FmPlay.NoOfPlayers;
            if (turn == 0)
            {
                GbPlayer1.Enabled = true;
                GbPlayer2.Enabled = false;
                GbPlayer3.Enabled = false;
                GbPlayer4.Enabled = false;
            }
            if(turn == 1)
            {
                GbPlayer1.Enabled = false;
                GbPlayer2.Enabled = true;
                GbPlayer3.Enabled = false;
                GbPlayer4.Enabled = false;
            }
            if (turn == 2)
            {
                GbPlayer1.Enabled = false;
                GbPlayer2.Enabled = false;
                GbPlayer3.Enabled = true;
                GbPlayer4.Enabled = false;
            }
            if (turn == 3)
            {
                GbPlayer1.Enabled = false;
                GbPlayer2.Enabled = false;
                GbPlayer3.Enabled = false;
                GbPlayer4.Enabled = true;
            }
        }
        private void CreateBoard() // creates the baord
        {
            int buttonsize = PlBoard.Width / myboard.Size; // creates identical sized buttions as well asighing a x coordinate (i) and a y coordinate (j)
            for(int i = 0; i < myboard.Size; i++)
            {
                for (int j = 0; j < myboard.Size; j++) 
                {
                    btnGrid[i, j] = new Button();
                    btnGrid[i,j].Height = buttonsize;
                    btnGrid[i,j].Width = buttonsize;
                    btnGrid[i, j].Click += GridButtonClick;
                    PlBoard.Controls.Add(btnGrid[i,j]);
                    btnGrid[i,j].Location = new Point(i*buttonsize,j*buttonsize);
                    btnGrid[i,j].Text = string.Empty;
                    btnGrid[i,j].Name = i + "_" + j;

                }
            }  // assigns the bonus tile colors
            btnGrid[0,0].BackColor = Color.Red;
            btnGrid[7,0].BackColor = Color.Red;
            btnGrid[14,0].BackColor = Color.Red;
            btnGrid[0,7].BackColor = Color.Red;
            btnGrid[14,7].BackColor = Color.Red;
            btnGrid[0,14].BackColor = Color.Red;
            btnGrid[7,14].BackColor = Color.Red;
            btnGrid[14,14].BackColor = Color.Red;
            btnGrid[7,7].BackColor = Color.Orange;
            btnGrid[1,1].BackColor = Color.MediumPurple;
            btnGrid[2,2].BackColor = Color.MediumPurple;
            btnGrid[3,3].BackColor = Color.MediumPurple;
            btnGrid[4,4].BackColor = Color.MediumPurple;
            btnGrid[1,13].BackColor = Color.MediumPurple;
            btnGrid[2,12].BackColor = Color.MediumPurple;
            btnGrid[3,11].BackColor = Color.MediumPurple;
            btnGrid[4,10].BackColor = Color.MediumPurple;
            btnGrid[13,1].BackColor = Color.MediumPurple;
            btnGrid[12,2].BackColor = Color.MediumPurple;
            btnGrid[11,3].BackColor = Color.MediumPurple;
            btnGrid[10,4].BackColor = Color.MediumPurple;
            btnGrid[13,13].BackColor = Color.MediumPurple;
            btnGrid[12,12].BackColor = Color.MediumPurple;
            btnGrid[11,11].BackColor = Color.MediumPurple;
            btnGrid[10,10].BackColor = Color.MediumPurple;
            btnGrid[5,1].BackColor = Color.Blue;
            btnGrid[5,5].BackColor = Color.Blue;
            btnGrid[5,9].BackColor = Color.Blue;
            btnGrid[13,5].BackColor = Color.Blue;
            btnGrid[9,1].BackColor = Color.Blue;
            btnGrid[9,5].BackColor = Color.Blue;
            btnGrid[9,9].BackColor = Color.Blue;
            btnGrid[9,13].BackColor = Color.Blue;
            btnGrid[1,5].BackColor = Color.Blue;
            btnGrid[1,9].BackColor = Color.Blue;
            btnGrid[5,13].BackColor = Color.Blue;
            btnGrid[13,9].BackColor = Color.Blue;
            btnGrid[0,3].BackColor = Color.LightBlue;
            btnGrid[0,11].BackColor = Color.LightBlue;
            btnGrid[11,0].BackColor = Color.LightBlue;
            btnGrid[3,0].BackColor = Color.LightBlue;
            btnGrid[14,3].BackColor = Color.LightBlue;
            btnGrid[14,11].BackColor = Color.LightBlue;
            btnGrid[11,14].BackColor = Color.LightBlue;
            btnGrid[3,14].BackColor = Color.LightBlue;
            btnGrid[2,8].BackColor = Color.LightBlue;
            btnGrid[2,6].BackColor = Color.LightBlue;
            btnGrid[3,7].BackColor = Color.LightBlue;
            btnGrid[8,2].BackColor = Color.LightBlue;
            btnGrid[7,3].BackColor = Color.LightBlue;
            btnGrid[6,2].BackColor = Color.LightBlue;
            btnGrid[6,6].BackColor = Color.LightBlue;
            btnGrid[8,6].BackColor = Color.LightBlue;
            btnGrid[8,8].BackColor = Color.LightBlue;
            btnGrid[6,8].BackColor = Color.LightBlue;
            btnGrid[6,12].BackColor = Color.LightBlue;
            btnGrid[8,12].BackColor = Color.LightBlue;
            btnGrid[7,11].BackColor = Color.LightBlue;
            btnGrid[12,8].BackColor = Color.LightBlue;
            btnGrid[12,6].BackColor = Color.LightBlue;
            btnGrid[11,7].BackColor = Color.LightBlue;
        }
        string Xcoord = string.Empty;
        string Ycoord = string.Empty;
        string pname = string.Empty;
        private void GridButtonClick(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button.Text != string.Empty && Roundtiles.Count == 0)
            {
                Roundtiles.Push(button.Text);
                button.Text = string.Empty;
            }
            else if (Roundtiles.Count == 0 || (button.Text != string.Empty && Roundtiles.Count == 1 ))
            { 


            }
            else if(Roundtiles.Last() == "0")
            {
                FmInputChar FmInput = new FmInputChar();
                FmInput.ShowDialog();
                button.Text = FmInputChar.BlankLetter;
                Roundtiles.Pop();
            }
            else
            {
                button.Text = Roundtiles.Pop();
            }
            string bUTTONNAME = button.Name;
            String[] Coordinates = bUTTONNAME.Split('_');
            Xcoord = Coordinates[0];
            Ycoord = Coordinates[1];
        }
        private void SelectedTile(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if(button.Text != string.Empty)
            {
                pname = button.Text;
                if(Roundtiles.Count < 1)
                {
                    Roundtiles.Push(pname);
                    button.Text = string.Empty;
                }
            }
            else if (Roundtiles.Count == 1)
            {
                button.Text = Roundtiles.Pop();
                Xcoord = string.Empty;
                Ycoord = string.Empty;
            }
            
        }
        private void IntialTiles() // places down tiles for each player at the start of the game 
        {
            if(FmPlay.NoOfPlayers == 2)
            {
                foreach (var button in GbPlayer1.Controls.OfType<Button>())
                {
                    button.Text = Convert.ToString(bag.Pop());
                }
                foreach (var button in GbPlayer2.Controls.OfType<Button>())
                {
                    button.Text = Convert.ToString(bag.Pop());
                }
            }
            else if(FmPlay.NoOfPlayers == 3)
            {
                foreach (var button in GbPlayer1.Controls.OfType<Button>())
                {
                    button.Text = Convert.ToString(bag.Pop());
                }
                foreach (var button in GbPlayer2.Controls.OfType<Button>())
                {
                    button.Text = Convert.ToString(bag.Pop());
                }
                foreach (var button in GbPlayer3.Controls.OfType<Button>())
                {
                    button.Text = Convert.ToString(bag.Pop());
                }
            }
            else if(FmPlay.NoOfPlayers == 4)
            {
                foreach (var button in GbPlayer1.Controls.OfType<Button>())
                {
                    button.Text = Convert.ToString(bag.Pop());
                }
                foreach (var button in GbPlayer2.Controls.OfType<Button>())
                {
                    button.Text = Convert.ToString(bag.Pop());
                }
                foreach (var button in GbPlayer3.Controls.OfType<Button>())
                {
                    button.Text = Convert.ToString(bag.Pop());
                }
                foreach (var button in GbPlayer4.Controls.OfType<Button>())
                {
                    button.Text = Convert.ToString(bag.Pop());
                }
            }
        }
        private string HorizontalWordChecker() // searches though the cells and get the word horizontally 
        {
            int xC = int.Parse(Xcoord);
            int yC = int.Parse(Ycoord);
            string HWord = btnGrid[xC,yC].Text;
            int[,] HWordcoord;
            int i = 1;
            try
            {
                while (xC + i < 15 && btnGrid[xC + i, yC].Text != string.Empty)
                {
                    HWord = HWord + btnGrid[xC + i, yC].Text;
                    i++;
                }
            }
            catch
            {

            }
            i = 1;
            try
            {
                while (xC - i < 15 && btnGrid[xC - i, yC].Text != string.Empty)
                {
                    HWord = btnGrid[xC - i, yC].Text + HWord;
                    i++;
                }
            }
            catch 
            {
                
            }
            if (HWord.Length <= 1)
            {
                HWord = string.Empty;
            }
            return HWord;
        }
        private string VerticalWordChecker() // searches through the cells and get the word that is made vertically
        {
            int xC = int.Parse(Xcoord);
            int yC = int.Parse(Ycoord);
            string HWord = btnGrid[xC, yC].Text;
            int i = 1;
            try
            {
                while (btnGrid[xC, yC + i].Text != string.Empty)
                {
                    HWord = HWord + btnGrid[xC, yC + i].Text;
                    i++;
                }
            }
            catch
            {

            }
            i = 1;
            try
            {
                while (btnGrid[xC, yC - i].Text != string.Empty)
                {
                    HWord = btnGrid[xC, yC - i].Text + HWord;
                    i++;
                }
                
            }
            catch
            {

            }
            if (HWord.Length <= 1)
            {
                HWord = string.Empty;
            }
            return HWord;
        }
        
        private int Htruevalue() // gets the value for horizontal words placed 
        {
            int Value = 0;
            int xC = int.Parse(Xcoord);
            int yC = int.Parse(Ycoord);
            bool X3 = false;
            bool X2 = false;
            if (btnGrid[xC, yC].BackColor == Color.DarkBlue) // checks if its on a triple letter square and triples the letter value of it only
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text)) * 3;
            }
            else if (btnGrid[xC, yC].BackColor == Color.LightBlue) // checks if its on a double letter square and double the value of that only 
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text)) * 2;
            }
            else if (btnGrid[xC, yC].BackColor == Color.Red) // checks if the square is a triple word square and sets the multiplier to true
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text));
                X3 = true;
            }
            else if (btnGrid[xC, yC].BackColor == Color.MediumPurple) // checks if the square is a double word square and sets the multiplier to true
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text));
                X2 = true;
            }
            else // if its not on a special square it jsut ususes the value
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text));
            }
            btnGrid[xC, yC].Enabled = false;
            int i = 1;
            try
            {
                while (btnGrid[xC + i, yC].Text != string.Empty && xC + i < 15)
                {
                    if (btnGrid[xC + i, yC].BackColor == Color.DarkBlue) // checks if its on a triple letter square and triples the letter value of it only
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC + i, yC].Text)) * 3;
                    }
                    else if (btnGrid[xC + i, yC].BackColor == Color.LightBlue) // checks if its on a double letter square and double the value of that only 
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC + i, yC].Text)) * 2;
                    }
                    else if (btnGrid[xC + i, yC].BackColor == Color.Red) // checks if the square is a triple word square and sets the multiplier to true
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC + i, yC].Text));
                        X3 = true;
                    }
                    else if (btnGrid[xC + i, yC].BackColor == Color.MediumPurple) // checks if the square is a double word square and sets the multiplier to true
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC + i, yC].Text));
                        X2 = true;
                    }
                    else // if its not on a special square it jsut ususes the value
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC + i, yC].Text));
                    }
                    btnGrid[xC + i, yC].Enabled = false;
                    i++;
                }
            }
            catch
            {

            }
            i = 1;
            try
            {
                while (btnGrid[xC - i, yC].Text != string.Empty && xC - i > -1)
                {
                    if (btnGrid[xC - i, yC].BackColor == Color.DarkBlue) // checks if its on a triple letter square and triples the letter value of it only
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC - i, yC].Text)) * 3;
                    }
                    else if (btnGrid[xC - i, yC].BackColor == Color.LightBlue) // checks if its on a double letter square and double the value of that only 
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC - i, yC].Text)) * 2;
                    }
                    else if (btnGrid[xC - i, yC].BackColor == Color.Red) // checks if the square is a triple word square and sets the multiplier to true
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC - i, yC].Text));
                        X3 = true;
                    }
                    else if (btnGrid[xC - i, yC].BackColor == Color.MediumPurple) // checks if the square is a double word square and sets the multiplier to true
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC - i, yC].Text));
                        X2 = true;
                    }
                    else // if its not on a special square it jsut ususes the value
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC - i, yC].Text));
                    }
                    btnGrid[xC - i, yC].Enabled = false;
                    i++;
                }
                if (X3 == true)  // if x3 multiplier is true the whole word score is multiplied
                {
                    Value = Value * 3;
                }
                else if (X2 == true)  // if x2 multiplier is true the whole word score is multiplied
                {
                    Value = Value * 2;
                }
            }
            catch 
            { 
            
            }
            return Value;   
        }
        private int Vtruevalue() // get the value for vertical word placed 
        {
            int Value = 0;
            int xC = int.Parse(Xcoord);
            int yC = int.Parse(Ycoord);
            bool X3 = false;
            bool X2 = false;
            if (btnGrid[xC, yC].BackColor == Color.DarkBlue) // checks if its on a triple letter square and triples the letter value of it only
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text)) * 3;
            }
            else if (btnGrid[xC, yC].BackColor == Color.LightBlue) // checks if its on a double letter square and double the value of that only 
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text)) * 2;
            } 
            else if (btnGrid[xC, yC].BackColor == Color.Red) // checks if the square is a triple word square and sets the multiplier to true
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text));
                X3 = true;
            }
            else if (btnGrid[xC, yC].BackColor == Color.MediumPurple) // checks if the square is a double word square and sets the multiplier to true
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text));
                X2 = true;
            }
            else  // if its not on a special square it jsut ususes the value
            {
                Value = Value + lettervalue(char.Parse(btnGrid[xC, yC].Text));
            }
            btnGrid[xC, yC].Enabled = false;
            int i = 1;
            try
            {
                while (btnGrid[xC, yC + i].Text != string.Empty && yC + i < 15)
                {
                    if (btnGrid[xC, yC + i].BackColor == Color.DarkBlue) // checks if its on a triple letter square and triples the letter value of it only
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC + i].Text)) * 3;
                    }
                    else if (btnGrid[xC, yC + i].BackColor == Color.LightBlue) // checks if its on a double letter square and double the value of that only 
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC + i].Text)) * 2;
                    }
                    else if (btnGrid[xC, yC + i].BackColor == Color.Red) // checks if the square is a triple word square and sets the multiplier to true
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC + i].Text));
                        X3 = true;
                    }
                    else if (btnGrid[xC, yC + i].BackColor == Color.MediumPurple) // checks if the square is a double word square and sets the multiplier to true
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC + i].Text));
                        X2 = true;
                    }
                    else // if its not on a special square it jsut ususes the value
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC + i].Text));
                    }
                    btnGrid[xC, yC + i].Enabled = false;
                    i++;
                }
            }
            catch 
            { 
            
            }
            i = 1;
            try
            {
                while (btnGrid[xC, yC - i].Text != string.Empty && yC - i > -1)
                {
                    if (btnGrid[xC, yC - i].BackColor == Color.DarkBlue) // checks if its on a triple letter square and triples the letter value of it only
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC - i].Text)) * 3;
                    }
                    else if (btnGrid[xC, yC - i].BackColor == Color.LightBlue) // checks if its on a double letter square and double the value of that only 
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC - i].Text)) * 2;
                    }
                    else if (btnGrid[xC, yC - i].BackColor == Color.Red) // checks if the square is a triple word square and sets the multiplier to true
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC - i].Text));
                        X3 = true;
                    }
                    else if (btnGrid[xC, yC - i].BackColor == Color.MediumPurple) // checks if the square is a double word square and sets the multiplier to true
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC - i].Text));
                        X2 = true;
                    }
                    else // if its not on a special square it jsut ususes the value
                    {
                        Value = Value + lettervalue(char.Parse(btnGrid[xC, yC - i].Text));
                    }
                    btnGrid[xC, yC - i].Enabled = false;
                    i++;
                }
                if (X3 == true) // if x3 multiplier is true the whole word score is multiplied
                {
                    Value = Value * 3;
                }
                else if (X2 == true) // if x2 multiplier is true the whole word score is multiplied
                {
                    Value = Value * 2;
                }
            }
            catch
            {

            }
            return Value;

        }

        private void btEndGame_Click(object sender, EventArgs e)
        {
            Close();
            FmWinner Fmwin = new FmWinner();
            Fmwin.ShowDialog();
        }
        int GameTimeLeft = 60 * FmPlay.vGameTimer;
        int RoundTimeLeft = FmPlay.vRoundTimer;
        private void Seconds_Tick(object sender, EventArgs e) // dispalys the timers on the board
        {
            GameTimeLeft--;
            int minutes = GameTimeLeft / 60;
            int seconds = GameTimeLeft % 60;
            lbGameTimer.Text = $"Game Time Left: {minutes:D2}:{seconds:D2}";
            RoundTimeLeft--;
            int Rminutes = RoundTimeLeft / 60;
            int Rseconds = RoundTimeLeft % 60;
            lbRoundTimer.Text = $"Round Time Left: {Rminutes:D2}:{Rseconds:D2}";

        }

        private void RoundTimer_Tick(object sender, EventArgs e) // ends the round when the timer hits
        {
            EndRound();
            RoundTimeLeft = FmPlay.vRoundTimer;
        }

        private void GameTimer_Tick(object sender, EventArgs e) // ends the game when the timer hits
        {
            Close();
            btEndGame.Show();
        }
        private void EndRound() // all the functions that happens at the end of each round
        {
            if (Xcoord == string.Empty && Ycoord == string.Empty)
            {
                roundcalulator(0);
                turnsetter();
            }
            else
            {
                horizontalword = HorizontalWordChecker();
                verticalword = VerticalWordChecker();
                if (btnGrid[7, 7].Text == string.Empty)
                {
                    lbTryAgain.Text = "place on the middle";
                    lbTryAgain.Show();
                }
                else
                {
                    lbTryAgain.Text = "Try Again";
                    if ((verticalword.Length > 1 || horizontalword.Length > 1) && Roundtiles.Count == 0)
                    {
                        if (OnlineWordchecker(verticalword) == true || OnlineWordchecker(horizontalword) == true)
                        {
                            if (verticalword.Length > 1 && OnlineWordchecker(verticalword) == true)
                            {
                                Number1 = Vtruevalue();
                                tbDefinitions.Text = definitions(verticalword).Trim();
                                lbTryAgain.Hide();

                            }
                            else if (horizontalword.Length > 1 && OnlineWordchecker(horizontalword) == true)
                            {
                                Number2 = Htruevalue();
                                tbDefinitions.Text = definitions(horizontalword).Trim();
                                lbTryAgain.Hide();

                            }
                            int totalnumber = Number1 + Number2;
                            roundcalulator(totalnumber);
                            turnsetter();
                            Ycoord = string.Empty;
                            Xcoord = string.Empty;
                        }
                        else
                        {
                            lbTryAgain.Show();
                        }
                    }
                    else
                    {
                        lbTryAgain.Show();
                    }
                }
            }

            GC.Collect();

            if (bag.Count() == 0) // if the bag is empty then the game ends and the winner is anounced on the winner form.
            {
                btEndGame.Show();
            }
            RoundTimeLeft = FmPlay.vRoundTimer;

        } // all the functions that happens at the end of each round
    }   
}
