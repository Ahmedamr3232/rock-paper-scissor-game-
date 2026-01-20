using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp5.Properties;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        enum enchoice { rock = 0, paper = 1, scissors = 2 };
        enchoice playerchoice;
        enum enwin { player = 0, computer = 1, draw = 2 };      enchoice computerchoice;
        enwin winner;
        short numofrounds = 0;
        short numofplayerrounds = 0;
        short playerwins = 0;
        short computerwins = 0;
        short draw = 0; 
        public Form1()
        {
            InitializeComponent();
          
        }
        enchoice generatecomputerchoice()
        {
            Random rnd = new Random();

            return (enchoice)rnd.Next(0, 3);

        }
        enwin whowinthematch(enchoice playerchoice, enchoice computerchoice)
        {
            if (playerchoice == computerchoice)
            {

                return enwin.draw;


            }
            if (playerchoice == enchoice.paper && computerchoice == enchoice.rock)
            { return enwin.player; }
            else if (playerchoice == enchoice.scissors && computerchoice == enchoice.paper)
            {
                return enwin.player;
            }
            else if (playerchoice == enchoice.rock && computerchoice == enchoice.scissors)
            {
                return enwin.player;

            }
            else
            {
                return enwin.computer;
            }

        }
        
        void changeplayerimage(enchoice player)
        {

            switch (player)
            {
                case enchoice.paper:
                    pbplayer.Image = Resources.document;
                    break;
                case enchoice.rock:
                    pbplayer.Image = Resources.asteroid;
                    break;
                case enchoice.scissors:
                    pbplayer.Image = Resources.scissors;
                    break;

            }
        
        }
        void changecomputerimage(enchoice computer)
        {
            switch (computer)
            {
                case enchoice.paper:
                    Pbcomputer.Image = Resources.document;
                    break;
                case enchoice.rock:
                    Pbcomputer.Image = Resources.asteroid;
                    break;
                case enchoice.scissors:
                    Pbcomputer.Image = Resources.scissors;
                    break;

            }



        }
        bool isavailabletoplay()
        {
            if (numofplayerrounds <numofrounds)

                return true;
            else
            {
                return false; 

            }



          
        }
        void changeimages(enchoice player, enchoice computer)
        {
            changeplayerimage(player);
            changecomputerimage(computer);
        
        }
        string computername(enchoice
            computer)

        {
            string[]arr = { "Rock", "Paper", "Scissor" };

            return arr[(short)computer];
        }
        void updatethewins(enwin winner)
        {
           
      
            
            if (winner == enwin.player)

            {
                playerwins++;
                lbplayer.Text = playerwins.ToString(); 

            }
            else if (winner == enwin.computer)
            {
                computerwins++;
                lbcomputer.Text = computerwins.ToString(); 

            }
            else if (winner == enwin.draw)
            {
                draw++;
                lbdraw.Text = draw.ToString(); 



            }

        }
        void changetherounds()
        {
            numofplayerrounds++; 
            lbplayedrounds.Text = numofplayerrounds.ToString();
    
        
        
        
        
        
        }
        void resetalllabels()
        {
            lbcomputer.Text = "0";
            lbplayedrounds.Text = "0";
            lbplayer.Text = "0";
            lbnumofrounds.Text = "0";
            lbdraw.Text = "0";
         
        }
        void resetimages()

        {
            pbplayer.Image = null;
            Pbcomputer.Image = null;
        }
        void resetdigits()
        {
            numofplayerrounds = 0;
            numofrounds = 0;
            playerwins = 0;
            computerwins = 0;
            draw = 0;
        
        }
        void resetbutton()
        {
            button1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            label6.Visible = true;
            msknumofrounds.Visible = true;
            button4.Visible = true;
        }
        void reset()
        {

            resetalllabels();
            resetdigits();
            resetimages(); 
            resetbutton();
        
        }

        enwin whowinnthegame()
        {
            if (playerwins == computerwins)
                return enwin.draw;
            else if (playerwins > computerwins)
            { return enwin.player; }
            return enwin.computer; 
        
        }
        string winnermessage(enwin winner)
        { 
        switch(winner)
            {
                case enwin.draw:
                    return "no win the game";
                    break;
                    case enwin.player:
                    return "Player win the game";
                    break;
                case enwin.computer:
                    return "computer win the game ";
                    break; 

            }

            return ""; 
        }
        void endthegame()
        {
            MessageBox.Show(winnermessage(whowinnthegame()) );
            reset();         
        }
        void startgame(enchoice player)
        {if (isavailabletoplay())
            {
                changetherounds();
                playerchoice = player;
                computerchoice = generatecomputerchoice();
                changeimages(playerchoice, computerchoice);
                winner = whowinthematch(playerchoice, computerchoice);
                lbcomputerchoice.Text = computername(computerchoice);
                updatethewins(winner); 
            }
            else
            {


                endthegame(); 
            }
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            startgame(enchoice.rock);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            startgame(enchoice.paper);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            startgame(enchoice.scissors);
        }

       

        
        private void button4_Click(object sender, EventArgs e)
        {if (!string.IsNullOrEmpty(msknumofrounds.Text)) {
           if (short.Parse(msknumofrounds.Text)>0)
            {         
            button1.Visible = true;
            button2.Visible = true;
            button3.Visible = true;
            label6.Visible = false;
            msknumofrounds.Visible = false;
            button4.Visible = false;
            numofrounds = short.Parse(msknumofrounds.Text);
            lbnumofrounds.Text = msknumofrounds.Text;
                }
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            reset();
        }
    }
}