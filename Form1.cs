using System;
using System.Drawing;
using System.Windows.Forms;
using TicTacToe.Properties;

namespace TicTacToe
{
    public partial class Form1 : Form
    {

        enum ePlayers
        {
            ePlayer1,
            ePlayer2
        };


        enum enWinner
        {
            Player1,
            Player2,
            Draw,
            GameInProgress
        }


        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }


        stGameStatus GameStatus;

        ePlayers PlayerTurn = ePlayers.ePlayer1;


        public Form1()
        {
            InitializeComponent();

            RestartGame();
        }



        public bool CheckValues(Button Btn1, Button Btn2, Button Btn3)
        {

            if (Btn1.Tag.ToString() != "?" &&
                Btn1.Tag.ToString() == Btn2.Tag.ToString() &&
                Btn1.Tag.ToString() == Btn3.Tag.ToString())
            {

                Btn1.BackColor = Color.GreenYellow;
                Btn2.BackColor = Color.GreenYellow;
                Btn3.BackColor = Color.GreenYellow;


                if (Btn1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                }


                GameStatus.GameOver = true;

                return true;
            }


            return false;
        }



        public void CheckWinner()
        {

            if (CheckValues(button2, button3, button4))
                return;


            if (CheckValues(button5, button6, button7))
                return;


            if (CheckValues(button8, button9, button10))
                return;



            if (CheckValues(button2, button5, button8))
                return;


            if (CheckValues(button3, button6, button9))
                return;


            if (CheckValues(button4, button7, button10))
                return;



            if (CheckValues(button2, button6, button10))
                return;


            if (CheckValues(button4, button6, button8))
                return;

        }




        public void ChangeImage(Button Btn)
        {

            if (GameStatus.GameOver)
            {
                return;
            }



            if (Btn.Tag.ToString() != "?")
            {
                MessageBox.Show("Wrong Choice");
                return;
            }



            if (PlayerTurn == ePlayers.ePlayer1)
            {

                Btn.Image = Resources.X;
                Btn.Tag = "X";

            }
            else
            {

                Btn.Image = Resources.O;
                Btn.Tag = "O";

            }


            GameStatus.PlayCount++;



            CheckWinner();



            if (GameStatus.GameOver)
            {
                EndGame();
                return;
            }



            if (GameStatus.PlayCount == 9)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;

                EndGame();
                return;
            }



            SwitchPlayer();

        }





        private void SwitchPlayer()
        {

            if (PlayerTurn == ePlayers.ePlayer1)
            {
                PlayerTurn = ePlayers.ePlayer2;
                lbPlayerName.Text = "Player 2";
            }
            else
            {
                PlayerTurn = ePlayers.ePlayer1;
                lbPlayerName.Text = "Player 1";
            }

        }





        private void EndGame()
        {

            lbTurn.Text = "Game Over";


            switch (GameStatus.Winner)
            {

                case enWinner.Player1:
                    lbWinner.Text = "Player 1";
                    break;


                case enWinner.Player2:
                    lbWinner.Text = "Player 2";
                    break;


                case enWinner.Draw:
                    lbWinner.Text = "Draw";
                    break;

            }


            MessageBox.Show("Game Over",
                "Game Over",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

        }




        private void RestButton(Button btn)
        {
            btn.Image = Resources.question_mark_96;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;
        }

        private void RestartGame()
        {

            RestButton(button2);
            RestButton(button3);
            RestButton(button4);

            RestButton(button5);
            RestButton(button6);
            RestButton(button7);

            RestButton(button8);
            RestButton(button9);
            RestButton(button10);



            PlayerTurn = ePlayers.ePlayer1;


            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;

            lbTurn.Text = "Turn";
            lbPlayerName.Text = "Player 1";
            lbWinner.Text = "In Progress";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChangeImage(button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ChangeImage(button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ChangeImage(button4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ChangeImage(button5);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ChangeImage(button6);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ChangeImage(button7);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ChangeImage(button8);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ChangeImage(button9);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ChangeImage(button10);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RestartGame();
        }
    }
}