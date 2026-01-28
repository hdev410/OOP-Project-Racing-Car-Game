using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.LinkLabel;
using System.Runtime.InteropServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;
using System.Media;
using Test;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;


namespace Test
{
    public partial class OOP : Form
    {
        Player Player1 = new Player(player1.avatar1,player1.mana1,player1.power1,player1.isPower1);
        Player Player2 = new Player(player2.avatar2, player2.mana2, player2.power2,player2.isPower2);
        int score;
        SoundPlayer freeze;
        SoundPlayer MusicInGame;
        SoundPlayer MusicOutGame;
        SoundPlayer click;
        SoundPlayer selected;
        SoundPlayer gameover;
        bool bg = false;

        carA1 cara1 = new carA1();
        carA2 cara2 = new carA2();
        carA3 cara3 = new carA3();
        
        obstacle obj = new obstacle();
       
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
           (
        int nLeftRect,
        int nTopRect,
        int nRightRect,
        int nBottomRect,
        int nWidthEllipse,
        int nHeightEllipse

           );

        
        public OOP()
        {
            InitializeComponent();
            MXP.URL = @"GravityFallWeird.wav";
            MXP.settings.playCount = 9999; // repeating the music when it ends
            MXP.Visible = false;
            MusicOutGame = new SoundPlayer(@"GravityFallWeird.wav");
            MusicOutGame.PlayLooping();
        }
        
       
        //*Game Mode Screen*
        bool is2player, is1player;
        private void button1player_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            is1player = true;
            is2player = false;
            MainScreen.Visible = false;
            Score.Visible = true;
            panel1.Visible = false;
            selectionScreen = true;
        }
        private void button2player_Click(object sender, EventArgs e)
        {

            click = new SoundPlayer(@"click.wav");
            click.Play();
            is2player = true;
            is1player = false;
            MainScreen.Visible = false;
            Score.Visible = false;
            panel1.Visible = true;
            selectionScreen = true;

        }


        //*Game Selection Screen*
        bool IsA1, IsA2, IsA3;
        bool selectionScreen;
        void checkAcar()
        {
            if (IsA1 == false)
            {
                A1.Left = 2000;
                A1.Enabled = false;

            }
            if (IsA2 == false)
            {
                A2.Left = 2000;
                A2.Enabled = false;
            }
            if (IsA3 == false)
            {
                A3.Left = 2000;
                A3.Enabled = false;
            }
        }
        void selectionOfPlayer2(PictureBox A)
        {
            Player2.avatar = A;
            this.Controls.Add(A3);
            this.Controls.Add(A2);
            this.Controls.Add(A1);
            A1.BringToFront();
            A2.BringToFront();
            A3.BringToFront();
            SelectionScreen.Left = 2000;
            checkAcar();
            selectionScreen = false;
            Startbutton.Visible = true;
        }
        void selectionOfPlayer1(PictureBox B)
        {
            isSelected.Location = Select.Location;
            isSelected.Visible = true;
            Player1.avatar = B;
        }
        void PositionOf2Player(PictureBox player1, PictureBox player2)
        {
            player1.Location = new Point(431, 500);
            player2.Location = new Point(631, 500);
        }
        private void ExitToMain_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            MainScreen.Visible = true;
            MainScreen.BringToFront();
            selectionScreen = false;
            isSelected.Visible = false;
            Resetgame();
        }


        //*Game Play Screen*
        bool isgamestart;
        private void Startbutton_Click(object sender, EventArgs e)
        {
            MXP.URL = @"OnePunch.wav";
            MusicInGame = new SoundPlayer(@"OnePunch.wav");
            MusicInGame.PlayLooping();
            click = new SoundPlayer(@"click.wav");
            click.Play();
            isgamestart = true;
            Game_Time.Enabled = true;
            Startbutton.Visible = false;

        }
        private void GamePlayTime(object sender, EventArgs e)
        {
            Player1.mana = Mana1;
            Player1.power = Power1;

            Player2.mana = Mana2;
            Player2.power= Power2;

            score++;
            Score.Text = "Score : " + score;

            if (Player1.avatar == A1)
            {
                Player1.Movement(A1, cara1.Car1speed);
                cara1.Unstoptable(Player1.mana, Player1.power, Player1.ispower, Player2.avatar, obj1, obj2, obj3, A1, teleEffect);

            }
            if (Player1.avatar == A2)
            {
                Player1.Movement(A2, cara2.Car2speed);
                cara2.Luckycar(Player1.avatar, Player1.power, Player1.mana, cara1, cara3, cara2, teleEffect, freezeEffect, is1player, is2player, cara1.Car1speed, cara2.Car2speed, Luckybox, Luckybox2, obj1, obj2, obj3, A2);
            }
            if (Player1.avatar == A3)
            {
                Player1.Movement(A3, cara3.Car3speed);
                cara3.Freeze(Player1.mana, Player1.power, Player1.ispower, freezeEffect, is1player, is2player, cara1.Car1speed, cara2.Car2speed);
            }


            if (Player2.avatar == A1 || is1player == true && IsA1 == true)
            {
                Player2.Movement(A1, cara1.Car1speed);
                cara1.Unstoptable(Player2.mana, Player2.power, Player2.ispower, Player1.avatar, obj1, obj2, obj3, A1, teleEffect);

            }
            if (Player2.avatar == A2 || is1player == true && IsA2 == true)
            {
                Player2.Movement(A2, cara2.Car2speed);
                cara2.Luckycar(Player2.avatar, Player2.power, Player2.mana, cara1, cara3, cara2, teleEffect, freezeEffect, is1player, is2player, cara1.Car1speed, cara2.Car2speed, Luckybox, Luckybox2, obj1, obj2, obj3, A2);
            }
            if (Player2.avatar == A3 || is1player == true && IsA3 == true)
            {
                Player2.Movement(A3, cara3.Car3speed);
                cara3.Freeze(Player2.mana, Player2.power, Player2.ispower, freezeEffect, is1player, is2player, cara1.Car1speed, cara2.Car2speed);
            }

            obj.Track(obj1);
            obj.Track(obj2);
            obj.Track(obj3);
            obj.Track(line1);
            obj.Track(line2);
            obj.Track(line3);
            obj.Track(line4);


            checkIntersect();
            obj.SetObjectPosition(obj1, 700, 800, 290, 450);
            obj.SetObjectPosition(obj2, 900, 1000, 500, 650);
            obj.SetObjectPosition(obj3, 800, 900, 700, 819);
            obj.changePosition(obj1, obj2);
            obj.changePosition(obj3, obj2);

            //the car crash with the object
            Crash(A1, obj1);
            Crash(A1, obj2);
            Crash(A1, obj3);

            Crash(A2, obj1);
            Crash(A2, obj2);
            Crash(A2, obj3);

            Crash(A3, obj1);
            Crash(A3, obj2);
            Crash(A3, obj3);
            Level();
        }
        private void Exit_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            MXP.Ctlcontrols.stop();
            MXP.URL = @"GravityFallWeird.wav";
            MusicOutGame = new SoundPlayer(@"GravityFallWeird.wav");
            MusicOutGame.PlayLooping();
            Resetgame();
            // Hide the resume table
            ResumeTable.Visible = false;

            // Add the cars back to the chooseyourcar screen at their initial locations
            SelectionScreen.Controls.Add(A1);
            SelectionScreen.Controls.Add(A2);
            SelectionScreen.Controls.Add(A3);
            A1.BringToFront();
            A2.BringToFront();
            A3.BringToFront();
            A1.Left = 431;
            A1.Top = 500;
            A2.Left = 531;
            A2.Top = 500;
            A3.Left = 631;
            A3.Top = 500;

            SelectionScreen.Location = new Point(-8, -8);
        }
        private void Resumebutton_Click(object sender, EventArgs e)
        {

            if (isgameover == true)
            {

                Exit_Click(this, EventArgs.Empty);
            }
            else
            {
                Game_Time.Stop();

                ResumeTable.Visible = true;
                ResumeTable.BringToFront();
            }
        }
        private void Continue_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            if (isgamestart) Game_Time.Start();
            ResumeTable.Visible = false;
        }
        void Crash(PictureBox carcrash, PictureBox obtacle)
        {

            if (carcrash.Bounds.IntersectsWith(obtacle.Bounds))
            {
                if (score > Properties.Settings.Default.HighScore)
                {

                    Properties.Settings.Default.HighScore = score;
                    Properties.Settings.Default.Save();
                    highscoreresult.Text = "High Score: " + Properties.Settings.Default.HighScore;

                }
                scoreresult.Text = "Your Score: " + score;

                MXP.Ctlcontrols.stop();
                gameover = new SoundPlayer(@"GameOver.wav");
                gameover.Play();
                if (carcrash == Player1.avatar)
                {
                    playerwintext.Text = "Player2 WIN";
                }
                else
                {
                    playerwintext.Text = "Player1 WIN";
                }
                if (is2player == true)
                {
                    playerwintext.Visible = true;
                }
                if (is1player == true)
                {
                    Youlose.Visible = true;
                    ScoreTable.Visible = true;
                    ScoreTable.BringToFront();
                }
                Resumebutton.Enabled = true;

                gameOver();
            }

        }
        bool isgameover;
        void gameOver()
        {
            Game_Time.Stop();
            Resumebutton.Text = Exitbutton.Text;
            isgameover = true;
        }
        private void Resetgame()
        {
            ScoreTable.Visible = false;
            isSelected.Location = new Point(200, 481);
            isSelected.Visible = false;
            selectionScreen = true;

            teleEffect.Visible = false;
            freezeEffect.Visible = false;
            isgameover = false;
            Player1.avatar = new PictureBox();
            Player2.avatar = new PictureBox();
            Player1.mana.Width = 0;
            Player2.mana.Width = 0;
            Player1.power.Width = 150;
            Player2.power.Width = 150;
            cara1.Car1speed = 15;
            cara2.Car2speed = 15;
            cara3.Car3speed = 15;
            Player2.ispower = false;
            Player1.ispower = false;
            score = 0;
            obstacle.speedtrack = 10;
            playerwintext.Visible = false;
            IsA1 = false;
            IsA2 = false;
            IsA3 = false;
            Luckybox.Left = 509; Luckybox.Top = -200;
            Luckybox2.Left = 805; Luckybox2.Top = -100;
            obj1.Left = 359; obj1.Top = -150; obj2.Left = 783; obj2.Top = -300; obj3.Left = 587; obj3.Top = -200;
            line1.Left = line2.Left = line3.Left = line4.Left = 578; line1.Top = 0; line2.Top = 200; line3.Top = 400; line4.Top = 600;
            Game_Time.Enabled = false;
            isgamestart = false;
            Youlose.Visible = false;
        }
        void checkIntersect()
        {
            //check left and right
            if (Player1.avatar.Location.X < Player2.avatar.Location.X && Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
            {
                Player1.goright = false;
                Player2.goleft = false;
            }
            else if (Player1.avatar.Location.X > Player2.avatar.Location.X && Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
            {
                Player1.goleft = false;
                Player2.goright = false;
            }

            //check top and down
            if (Player1.avatar.Location.Y < Player2.avatar.Location.Y && Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
            {
                Player1.godown = false;
                Player2.goup = false;
            }
            else if (Player1.avatar.Location.Y > Player2.avatar.Location.Y && Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
            {
                Player1.goup = false;
                Player2.godown = false;
            }
        }
        public void Level()
        {
            if (score >= 2000)
            {
                obstacle.speedtrack = 20;

            }
            if (score >= 4000) obstacle.speedtrack = 30;
        }
       


        //Just make a picturebox look good
        private void Form2_Load(object sender, EventArgs e)
        {
            int savedHighScore = Properties.Settings.Default.HighScore;
            highscoreresult.Text = "High Score: " + savedHighScore;
            button1player.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, button1player.Width,
       button1player.Height, 50, 50));
            button2player.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, button2player.Width,
       button2player.Height, 50, 50));
            teleEffect.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, teleEffect.Width,
       teleEffect.Height, 500, 500));
            Luckybox.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Luckybox.Width,
       Luckybox.Height, 500, 500));
            Luckybox2.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Luckybox2.Width,
      Luckybox2.Height, 500, 500));
        }


        //Set the key for the player
        private void Gameplay_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Power
            if (e.KeyChar == 'q'&&isgamestart)
            {
                
                Player1.ispower = true;
               if (Power1.Width == 150 && Player1.avatar==A3||Power1.Width==150&&IsA2&&carA2.isPower3)
                {
                    freeze = new SoundPlayer(@"FreezeSound.wav");
                    freeze.Play();

                }
               
            }

            if (e.KeyChar == '/'&&isgamestart)
            {
                Player2.ispower= true;
                if (Power2.Width==150&& Player2.avatar==A3|| Power1.Width == 150 && IsA2 &&carA2.isPower3)
                {
                    freeze = new SoundPlayer(@"FreezeSound.wav");
                    freeze.Play();
                }
                
            }
            
            //Selection Screen
            if (e.KeyChar == 'd' && Select.Location.X < 608 && selectionScreen)
            {
                click = new SoundPlayer(@"click.wav");
                click.Play();
                Select.Left += 100;
            }
            if (e.KeyChar == 'a' && Select.Location.X > 408 && selectionScreen)
            {
                click = new SoundPlayer(@"click.wav");
                click.Play();
                Select.Left -= 100;
            }

          
            if (e.KeyChar == 'h' && Select.Location.X == 408 && IsA1 == false && selectionScreen)
            {
                selected = new SoundPlayer(@"Selected.wav");
                selected.Play();    
                IsA1 = true;
             
               
                Resumebutton.Text = "Resume";
                //1player
                if (is1player == true)
                {
                    selectionOfPlayer2(A1);
                }

                //2player
                if (is2player)
                {
                    if (IsA2==false&&IsA3==false)
                    {
                        selectionOfPlayer1(A1);
                    }
                    else
                    {
                        selectionOfPlayer2(A1);
                        if (IsA2)
                        {
                            PositionOf2Player(A2, A1);
                        }
                        if (IsA3)
                        {
                            PositionOf2Player(A3, A1);
                        }
                        
                    }
                }

            }

            
            if (e.KeyChar == 'h' && Select.Location.X == 508&&IsA2==false && selectionScreen)
            {
                selected = new SoundPlayer(@"Selected.wav");
                selected.Play();
                IsA2 = true;
               
                Resumebutton.Text = "Resume";
                //1player
                if (is1player == true)
                {
                    selectionOfPlayer2(A2);
                }

                //2player
                if (is2player == true )
                {

                    if (IsA1==false&&IsA3==false)
                    {
                        selectionOfPlayer1(A2);
                    }
                    else
                    {
                        selectionOfPlayer2(A2);
                        if (IsA3)
                        {
                            PositionOf2Player(A3,A2);
                        }
                        
                    }

                }
            }


            if (e.KeyChar == 'h' && Select.Location.X == 608&&IsA3 == false && selectionScreen)
            {
                selected = new SoundPlayer(@"Selected.wav");
                selected.Play();
                IsA3 = true;
               
               
                Resumebutton.Text = "Resume";
                //1player
                if (is1player == true)
                {
                    selectionOfPlayer2(A3);
                }

                //2player
                if (is2player == true )
                {

                    
                    if (IsA2==false&&IsA1==false)
                    {
                        selectionOfPlayer1(A3);

                    }
                    else
                    {
                        selectionOfPlayer2(A3);
                        if (IsA2)
                        {
                            PositionOf2Player(A2,A3);
                        }
                    }

                }

            }
        }
        private void Form2_KeyDown(object sender, KeyEventArgs e)
            {
                //Player1
                if (Player1.avatar.Location.X < Player2.avatar.Location.X || !Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
                {
                    if (e.KeyCode == Keys.A)
                    {
                        Player1.goleft = true;

                    }
                }

                if (Player1.avatar.Location.X > Player2.avatar.Location.X || !Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
                {
                    if (e.KeyCode == Keys.D)
                    {
                        Player1.goright = true;


                    }
                }

                if (Player1.avatar.Location.Y < Player2.avatar.Location.Y || !Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
                {
                    if (e.KeyCode == Keys.W)
                    {
                        Player1.goup = true;

                    }
                }

                if (Player1.avatar.Location.Y > Player2.avatar.Location.Y || !Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
                {
                    if (e.KeyCode == Keys.S)
                    {
                        Player1.godown = true;

                    }
                }


                //Player2
                if (Player1.avatar.Location.X > Player2.avatar.Location.X || !Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
                {
                    if (e.KeyCode == Keys.Left)
                    {
                        Player2.goleft = true;
                        
                    }
                }

                if (Player1.avatar.Location.X < Player2.avatar.Location.X || !Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
                {
                    if (e.KeyCode == Keys.Right)
                    {
                        Player2.goright = true;
                       
                    }
                }

                if (Player1.avatar.Location.Y > Player2.avatar.Location.Y || !Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
                {
                    if (e.KeyCode == Keys.Up)
                    {
                        Player2.goup = true;
                        
                    }
                }

                if (Player1.avatar.Location.Y < Player2.avatar.Location.Y || !Player1.avatar.Bounds.IntersectsWith(Player2.avatar.Bounds))
                {
                    if (e.KeyCode == Keys.Down)
                    {
                        Player2.godown = true;
                       
                    }

                }
            }
        private void Form2_KeyUp(object sender, KeyEventArgs e)
            {
                //Player1
                if (e.KeyCode == Keys.A)
                {
                    Player1.goleft = false;
                    
                }
                if (e.KeyCode == Keys.D)
                {
                    Player1.goright = false;

                }
                if (e.KeyCode == Keys.W)
                {
                    Player1.goup = false;

                }

                if (e.KeyCode == Keys.S)
                {
                    Player1.godown = false;

                }

                //Player2
                if (e.KeyCode == Keys.Left)
                {
                    Player2.goleft = false;
                }

                if (e.KeyCode == Keys.Right)
                {
                    Player2.goright = false;
                    
                }
                if (e.KeyCode == Keys.Up)
                {
                    Player2.goup = false;
                    
                }

                if (e.KeyCode == Keys.Down)
                {
                    Player2.godown = false;
                     
                }
            }

    }
}

class Player 
{
    public bool godown, goup, goright, goleft,ispower;
    public PictureBox avatar;
    public PictureBox mana;
    public PictureBox power;

    public Player( PictureBox avatar, PictureBox mana, PictureBox power,bool ispower)
    {
        this.avatar = avatar;
        this.mana = mana;
        this.power = power;
        this.ispower = ispower; 
    }
    public void Movement(PictureBox avatar, int carspeed)
    {
        if (goleft == true && avatar.Left > 260)
            avatar.Left -= carspeed;
        if (goright == true && avatar.Left < 820)
            avatar.Left += carspeed;

        if (goup == true && avatar.Top > 50)
            avatar.Top -= carspeed;
        if (godown == true && avatar.Top < 600)
            avatar.Top += carspeed;

    }

}

public class player1
{ 
    static public PictureBox avatar1= new PictureBox();
    static public PictureBox mana1= new PictureBox();
    static public PictureBox power1= new PictureBox();  
    static public bool isPower1;
}

public class player2
{
    static public PictureBox avatar2 = new PictureBox();
    static public PictureBox mana2 = new PictureBox();
    static public PictureBox power2 = new PictureBox();
    static public bool isPower2;
}


class car
{
    bool IsA1, IsA2, IsA3;
    int carspeed;

    public void increaseMana(PictureBox power, PictureBox mana)
    {
        if (power.Width == 0)
        {
            mana.Width++;
            if (mana.Width == 150)
            {
                power.Width = 150;

                mana.Width = 0;

            }
        }
    }
}

class carA1 : car
{
    int carA1speed=15;
    public int Car1speed
    { 
        get { return carA1speed; } set {  carA1speed = value; }
    }

    private void Tele(PictureBox carcrash, PictureBox obtacle,PictureBox effect)
    {

        if (carcrash.Bounds.IntersectsWith(obtacle.Bounds))
        {

            
            effect.Visible = true;
            Music.Teleport = new SoundPlayer(@"TeleSound.wav");
            Music.Teleport.Play();
            effect.Location = carcrash.Location;
            obtacle.Left = 3000;
        }

    }
    public void Unstoptable(PictureBox mana, PictureBox power, bool ispower, PictureBox enemy,PictureBox obj1temp,PictureBox obj2temp, PictureBox obj3temp,PictureBox A1,PictureBox effect)
    {
        Player Player1 = new Player(player1.avatar1, player1.mana1, player1.power1, player1.isPower1);
        Player Player2 = new Player(player2.avatar2, player2.mana2, player2.power2, player2.isPower2);
        if (ispower == true && power.Width > 0)
        {
            power.Width--;
            Tele(A1, obj1temp,effect);
            Tele(A1, obj2temp, effect);
            Tele(A1, obj3temp, effect);
            Random random = new Random();

            if (A1.Bounds.IntersectsWith(enemy.Bounds))
            {  
                effect.Visible = true;
                Music.Teleport = new SoundPlayer(@"TeleSound.wav");
                Music.Teleport.Play();
                enemy.Left = random.Next(300, 800);
                enemy.Top = random.Next(100, 600);
                effect.Location = enemy.Location;
            }
            if (power.Width == 0)
            {
                effect.Visible = false;
                if (Player1.ispower) Player1.ispower = false;
                else Player2.ispower = false;
            }
        }

        increaseMana(power, mana);

    }
}

class carA3 : car
{


    int carA3speed = 15;
    public int Car3speed
    {
        get { return carA3speed; }
        set { carA3speed = value; }
    }
    public void Freeze(PictureBox mana, PictureBox power, bool ispower,PictureBox effect,bool is1,bool is2, int speed1,int speed2)
    {
        Player Player1 = new Player(player1.avatar1, player1.mana1, player1.power1, player1.isPower1);
        Player Player2 = new Player(player2.avatar2, player2.mana2, player2.power2, player2.isPower2);
        int speedfreeze = 5;
        if (ispower == true && power.Width > 0)
        {
            power.Width-=2;

            effect.Location = new Point(221, 0);
            effect.Visible = true;

            if (is1) obstacle.speedtrack = speedfreeze;
            if (is2)
            {
                speed1 = speed2 = speedfreeze;
            }

            if (power.Width == 0)
            {

                effect.Left = 3000;
                obstacle.speedtrack = 10;
                if (Player2.ispower)
                {
                    Player2.ispower = false;
                }
                else
                {
                    Player1.ispower = false;
                }
                speed1 = speed2 = 15;
            }
        }
        increaseMana(power, mana);
    }
}

class carA2 : car
{
    obstacle obj = new obstacle();
    int carA2speed = 15;
    public int Car2speed
    {
        get { return carA2speed; }
        set { carA2speed = value; }
    }
    public static bool isPower1, isPower3;
    public void Luckycar(PictureBox avt,PictureBox power, PictureBox mana,carA1 cara1,carA3 cara3,carA2 cara2,PictureBox effect1,PictureBox effect2,bool is1,bool is2,int carspeed1,int carspeed2,PictureBox luckybox1,PictureBox luckybox2,PictureBox obj1,PictureBox obj2,PictureBox obj3,PictureBox A3)
    {
        Player Player1 = new Player(player1.avatar1, player1.mana1, player1.power1, player1.isPower1);
        Player Player2 = new Player(player2.avatar2, player2.mana2, player2.power2, player2.isPower2);
        if (avt.Bounds.IntersectsWith(luckybox1.Bounds))
        {
            isPower3 = true;
            Music.luckytime = new SoundPlayer(@"LuckySound.wav");
            Music.luckytime.Play();
            luckybox1.Top = -1000;
        }
        if (avt.Bounds.IntersectsWith(luckybox2.Bounds))
        {
            Music.luckytime = new SoundPlayer(@"LuckySound.wav");
            Music.luckytime.Play();
            isPower1 = true;
            luckybox2.Top = -1000;
        }
        obj.SetObjectPosition(luckybox2, 7000, 8000, 250, 500);
        obj.SetObjectPosition(luckybox1, 4000, 6000, 600, 800);
        obj.Track(luckybox1);
        obj.Track(luckybox2);
        if (isPower3 == true&& Player1.avatar==avt)
        {
            cara3.Freeze(Player1.mana, Player1.power, Player1.ispower, effect2, is1, is2, cara1.Car1speed, cara2.Car2speed);
        }
        if (isPower3 == true&& Player2.avatar == avt)
        {
            cara3.Freeze(Player2.mana, Player2.power, Player2.ispower, effect2, is1, is2, cara1.Car1speed, cara2.Car2speed);
        }
        if (isPower1 == true && Player1.avatar == avt)
        {
            cara1.Unstoptable(Player1.mana, Player1.power, Player1.ispower, Player2.avatar, obj1, obj2, obj3, A3, effect1);
        }
        if (isPower1 == true&& Player2.avatar==avt)
        {
            cara1.Unstoptable(Player2.mana, Player2.power, Player2.ispower, Player1.avatar, obj1, obj2, obj3,A3, effect1);
        }
        if (power.Width == 0)
        {
            isPower3 = false;
            isPower1 = false;
            increaseMana(power, mana);
           
        }
    }
}

class obstacle
{
    static public int speedtrack = 10;
    public void Track(PictureBox Track)
    {

        if (Track.Top < 700)
        {
            Track.Top += speedtrack;
        }
        else
        {
            Track.Top = -100;
        }
    }

    PictureBox temp = new PictureBox();
    public void changePosition(PictureBox obj,PictureBox obj2)
    {
        if (obj.Top < -200 && obj2.Top < -200)
        {
            temp.Image = obj.Image;
            obj.Image = obj2.Image;
            obj2.Image = temp.Image;
        }
    }
    //Set object random
    public void SetObjectPosition(PictureBox obj, int topMin, int topMax, int leftMin, int leftMax)
    {
        if (obj.Top == -100)
        {
            RandomPosition(obj, topMin, topMax, leftMin, leftMax);
        }
    }
    private void RandomPosition(PictureBox obj, int topMin, int topMax, int leftMin, int leftMax)
    {
        Random position = new Random();
        obj.Top = position.Next(topMin, topMax) * -1;
        obj.Left = position.Next(leftMin, leftMax);
    }
}

class Music
{
    public static SoundPlayer luckytime;
    public static SoundPlayer Teleport;
}

