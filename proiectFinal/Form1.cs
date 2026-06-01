using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proiectFinal
{
    public partial class Form1 : Form

    {
        private Player player;
        private Dealer dealer;
        private EndGame endGame;
        private bool gameInProgress = false;

        public Form1()
        {
            InitializeComponent();
            ShowStartScreen();
        }
        private void ShowStartScreen()
        {
           
            btnHit.Visible = false;
            btnStand.Visible = false;
            txtValPlayer.Visible = false;
            txtValDealer.Visible = false;
            label1.Visible = false;
            labValDealer.Visible = false;
            labRez.Visible = false;
            btnJoacaDinNou.Visible = false;
            btnIesire.Visible = false;

           
          
            buttonStart.Visible = true;
        }
        private void ShowGameScreen()
        {
            // Ascunde controalele de start
            buttonStart.Visible = false;

            // Arată controalele de joc
            btnHit.Visible = true;
            btnStand.Visible = true;
            txtValPlayer.Visible = true;
            txtValDealer.Visible = true;
            label1.Visible = true; // valoare ta player
            labValDealer.Visible = true;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e) // buton start joc
        {
            player = new Player();
            dealer = new Dealer();
            endGame = new EndGame();

            player.DealInitialCards();
            dealer.DealInitialCards();

            gameInProgress = true;

            txtValPlayer.Text = player.getPlayerHandValue().ToString();
            txtValDealer.Text = dealer.getDealerHandValue().ToString();

            labRez.Visible = false;
            btnJoacaDinNou.Visible = false;
            btnIesire.Visible = false;
            btnHit.Enabled = true;
            btnStand.Enabled = true;

            ShowGameScreen();

            if (player.HasBlackjack() || dealer.HasBlackjack())
            {
                EndGameNow();
            }
        }

        private void label1_Click(object sender, EventArgs e) // valoare ta 
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e) // valoare player txt
        {

        }

        private void txtValDealer_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnIesire_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnJoacaDinNou_Click(object sender, EventArgs e)
        {
            button1_Click(null, null);
        }

        private void btnStand_Click(object sender, EventArgs e)
        {
            if (!gameInProgress) return;

            dealer.dealerTurn();
            txtValDealer.Text = dealer.getDealerHandValue().ToString();
            EndGameNow();
        }

        private void btnHit_Click(object sender, EventArgs e)
        {
            if (!gameInProgress) return;

            player.Hit();
            txtValPlayer.Text = player.getPlayerHandValue().ToString();

            if (player.IsBust())
            {
                EndGameNow();
            }
        }

        private void label2_Click(object sender, EventArgs e) // valoare dealer
        {

        }
        private void EndGameNow()
        {
            gameInProgress = false;
            btnHit.Enabled = false;
            btnStand.Enabled = false;

            labRez.Text = endGame.showWinner(player, dealer);
            labRez.Visible = true;
            btnJoacaDinNou.Visible = true;
            btnIesire.Visible = true;
        }
    }
}
