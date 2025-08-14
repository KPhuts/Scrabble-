using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FmHowTP : Form
    {
        public FmHowTP()
        {
            InitializeComponent();
        }

        private void BtExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtRules_Click(object sender, EventArgs e) // tells the user about the rules of scrabble
        {
            TbHowTP.Text = "Playing The Game\r\n\r\nWhen starting a game players will take or be given 7 tiles from the Scrabble bag. The first word be put on the star square (located on the centre of the square) this square is also double the score of the word. After that the game will require the players to create words by branching of the words played previously.\r\n\r\nThere are three options during any turn. The player can place a word, they can exchange tiles for new tiles, or they can choose to pass. In most cases, players will try to place a word as the other two options will result in no score.\r\n\r\nWhen a player chooses to exchange tiles, they can choose to exchange one or all of the tiles they currently hold. After tiles are exchanged, the turn is over, and players will have to wait until their next turn to place a word on the board.\r\n\r\nPlayers can choose to pass at any time. They will forfeit that turn and hope to be able to play the next time. If any player passes two times in a row, the game will end and the one with the highest score will win.\r\n\r\nWhen a player uses all seven tiles to create a word on the board, the player will receive a 50-point bonus, in addition to the value of the word. If the game is near the end and players are not holding\r\n\r\nseven tiles, they do not get the bonus for using all of their tiles. This is only collected for seven letter words placed.\r\n\r\nThe game ends Once all tiles are gone from the bag and a single player has placed all of their tiles, the game will end and the player with the highest score wins.\r\n\r\nWhen the game ends, each player will count all points that are remaining on their tiles that have not been played. This amount will be deducted from the final score. An added bonus is awarded to the player that ended the game and has no remaining tiles. The tile values of all remaining players will be added to the score of the player who is out of tiles to produce the final score for the game.";
        }

        private void TbHowTP_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtHowTPboard_Click(object sender, EventArgs e) // tells the user about the board in scrabble
        {
            TbHowTP.Text = "The Board\r\n\r\nThe board consists of a 15 by 15 square grid which tiles are placed on to create a word.\r\n\r\nThe board also offers various opportunities to earn extra points though bonus squares the offers different multipliers for depending on what square the word is on. Some multiply the value on the tile and other multiply the value of the whole word. Giving great ways to advance your lead or catch up. Below are the bonus squares and what they do. All squares are single use only meaning once a player places a word here, it cannot be used as a multiplier by placing another word on the same square.";
        }

        private void BtBonuses_Click(object sender, EventArgs e) // tells the user about the bonuses in scrabble
        {
            TbHowTP.Text = "Bonuses\r\n\r\nThe board also offers various opportunities to earn extra points though bonus squares the offers different multipliers for depending on what square the word is on. Some multiply the value on the tile and other multiply the value of the whole word. Giving great ways to advance your lead or catch up. Below are the bonus squares and what they do. All squares are single use only meaning once a player places a word here, it cannot be used as a multiplier by placing another word on the same square.\r\n\r\nDouble Letter Scores - The light blue cells in the board are isolated and when these are used, they will double the value of the tile placed on that square.\r\n\r\nTriple Letter Score - The dark blue cell in the board will be worth triple the amount, so any tile placed here will earn more points.\r\n\r\nDouble Word Score - When a cell is light red in colour, it is a double word cell and these run diagonally on the board, towards the four corners. When a word is placed on these squares, the entire value of the word will be doubled.\r\n\r\nTriple Word Score - The dark red square is where the high points can be earned as this will triple the word score. Placing any word on these squares will boost points drastically. These are found on all four sides of the board and are equidistant from the corners. \r\n\r\nBonus square colour key: \r\n\r\nTriple word tile - Red \r\n\r\nDouble word square - Purple \r\n\r\nTriple letter square - Dark blue \r\n\r\nDouble letter square - Light blue.";
        }

        private void BtValid_Click(object sender, EventArgs e) // tells the users about what words are valid in scrabble
        {
            TbHowTP.Text = "Valid Words\r\n\r\nAll words found in the English dictionary is allowed however, suffixes, prefixes and abbreviations. Any word that requires the use of a hyphen or apostrophe cannot be played in the game. Any word that required the use of a capital letter is not allowed.";
        }

        private void FmHowTP_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e) // dispalys the points in the text box
        {
            TbHowTP.Text = "Points\r\n\r\n0 Points - Blank tile.\r\n\r\n1 Point - A, E, I, L, N, O, R, S, T and U.\r\n\r\n2 Points - D and G.\r\n\r\n3 Points - B, C, M and P.\r\n\r\n4 Points - F, H, V, W and Y.\r\n\r\n5 Points - K.\r\n\r\n8 Points - J and X.\r\n\r\n10 Points - Q and Z.";
        }
    }
}
