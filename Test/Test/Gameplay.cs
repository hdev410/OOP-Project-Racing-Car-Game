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
namespace Test
{
    public partial class Gameplay : Form
    {
        SoundPlayer freeze;
        SoundPlayer luckytime;
        SoundPlayer Teleport;
        SoundPlayer MusicInGame;
        SoundPlayer click;
        SoundPlayer selected;
        bool bg = false;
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

        
        public Gameplay()
        {
            InitializeComponent();// Everything UI(make box or make panel,... )in here (details of code go to Gameplay.Designer.cs)
            // set up the media player
            MXP.URL = @"MusicInGame.wav";
            MXP.settings.playCount = 9999; // repeating the music when it ends
            MXP.Ctlcontrols.stop();
            MXP.Visible = false;
        }
        public class Player : Gameplay
        {
            public static bool is2player, is1player;
            public static bool isPower;
            public static int score = 0;
            public static int carspeed = 15;
            public virtual void DirectionMove(PictureBox A)
            {

            }

            //the level for the player
            public static  void Level()
            {
                if (score >= 2000)
                {
                    speedtrack = 20;

                }
                if (score >= 4000) speedtrack = 30;
            }

        }
        
        public class Player1
        {
            
            public static int Player1speed = 15;
            public static bool goleft1, goright1, godown1,goup1,isPower1;
            public static PictureBox avartar1 =new PictureBox();
            public static PictureBox mana1=new PictureBox();
            public static PictureBox power1 = new PictureBox();
            
            public static void Player1Move(PictureBox A)
            {
                if (goleft1 == true && A.Left > 260)
                    A.Left -= Player1speed;
                if (goright1 == true && A.Left < 820)
                    A.Left += Player1speed;

                if (goup1 == true && A.Top > 50)
                    A.Top -= Player1speed;
                if (godown1 == true && A.Top < 600)
                    A.Top += Player1speed;

            }
        }
        
        public class Player2
        {
            public static int Player2speed = 15;
            public static bool goleft2, goright2, godown2, goup2,isPower2;
            public static  PictureBox avartar2 = new PictureBox();
            public static PictureBox mana2=new PictureBox();
            public static  PictureBox power2=new PictureBox();
            public static void Player2Move(PictureBox A)
            {
                if (goleft2 == true && A.Left > 260)
                    A.Left -= Player2speed;
                if (goright2 == true && A.Left < 820)
                    A.Left += Player2speed;
                
                if (goup2 == true && A.Top > 50)
                    A.Top -= Player2speed;
                if (godown2 == true && A.Top < 600)
                    A.Top += Player2speed;
            }
        }

        public class carA1 : Player
        {

            
           
        }
        public class carA3 : Player
        {

            public void frezee()
            {
            }
        }

        public void Invisible(PictureBox carcrash, PictureBox obtacle)
        {

            if (carcrash.Bounds.IntersectsWith(obtacle.Bounds))
            {
                chooseyourcar.Controls.Remove(teleEffect);
                this.Controls.Add(teleEffect);
                teleEffect.Visible = true;
                Teleport = new SoundPlayer(@"TeleSound.wav");
                Teleport.Play();
                teleEffect.Location = carcrash.Location;
                obtacle.Left = 3000;
            }

        }
        bool IsA1, IsA2, IsA3;
        
        public void timer1_Tick(object sender, EventArgs e)
        {
            checkisResume();
            Player1.mana1 = Mana1;
            Player1.power1 = Power1;

            Player2.mana2 = Mana2;
            Player2.power2 = Power2;

            Player.score++;
            Score.Text = "Score : " + Player.score;

            if (Player1.avartar1 == A1)
            {
                Player1.Player1Move(A1);
                Unstoptable1(Player1.mana1, Player1.power1,Player1.avartar1);
                
            }
            if (Player1.avartar1 == A2)
            {
                Player1.Player1Move(A2);
                Luckycar(Player1.avartar1, Player1.power1, Player1.mana1);
            }
            if (Player1.avartar1 == A3)
            {
                Player1.Player1Move(A3);
                Freeze1(Player1.mana1, Player1.power1);
            }
            

            if (Player2.avartar2 == A1 || Player.is1player==true&&IsA1==true)
            {
                Player2.Player2Move(A1);
                Unstoptable2(Player2.mana2, Player2.power2, Player2.avartar2);
                
            }
            if (Player2.avartar2 == A2||Player.is1player==true&&IsA2==true)
            {
                Player2.Player2Move(A2);
                Luckycar(Player2.avartar2, Player2.power2, Player2.mana2);
            }
            if (Player2.avartar2 == A3||Player.is1player==true&&IsA3==true)
            {
                Player2.Player2Move(A3);
                Freeze2(Player2.mana2, Player2.power2);
            }
            
            Track(obj1);
            Track(obj2);
            Track(obj3);
            Track(line1);
            Track(line2);
            Track(line3);
            Track(line4);


            checkIntersect();
            SetObjectPosition(obj1, 700, 800, 290, 450);
            SetObjectPosition(obj2, 900, 1000, 500, 650);
            SetObjectPosition(obj3, 800, 900, 700, 819);
            changePosition(obj1);
            changePosition(obj3);
           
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
            Player.Level();
           
        }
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
        //increase fuel after the power time is gone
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

        //Power and skill
        void Freeze2(PictureBox mana, PictureBox power)
        {
            int speedfreeze= 5;
            if (Player2.isPower2== true && power.Width > 0)
            {
                power.Width--;
                
                Main.Controls.Remove(freezeEffect);
                this.Controls.Add(freezeEffect);
                freezeEffect.Visible = true;
                Player2.Player2speed = 25;
                if (Player.is1player == true) speedtrack = speedfreeze;
                Player1.Player1speed = speedfreeze;
                
                if (power.Width == 0)
                {
                    Player2.Player2speed = 15;
                    this.Controls.Remove(freezeEffect);
                    speedtrack = 10;
                    Player2.isPower2 = false;
                    Player1.Player1speed = 15;
                }
            }
                increaseMana(power, mana);
          
        }
        void Freeze1(PictureBox mana, PictureBox power)
        {
            int speedfreeze = 5;
            if (Player1.isPower1 == true && power.Width > 0)
            {
                power.Width--;

                Main.Controls.Remove(freezeEffect);
                this.Controls.Add(freezeEffect);
                freezeEffect.Visible = true;
                Player1.Player1speed = 25;
                if (Player.is1player == true) speedtrack = speedfreeze;
                Player2.Player2speed = speedfreeze;
                if (power.Width == 0)
                {
                    Player1.Player1speed = 15;
                    this.Controls.Remove(freezeEffect);
                    speedtrack = 10;
                    Player1.isPower1 = false;
                    Player2.Player2speed= 15;
                }
            }
            increaseMana(power, mana);

        }
        void Unstoptable1(PictureBox mana, PictureBox power,PictureBox avartar)
        {
            if (Player1.isPower1 == true && power.Width > 0)
            {
                power.Width--;
                Invisible(avartar, obj1);
                Invisible(avartar, obj2);
                Invisible(avartar, obj3);
                Random random = new Random();
                
                if (avartar.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    chooseyourcar.Controls.Remove(teleEffect);
                    this.Controls.Add(teleEffect);
                    teleEffect.Visible = true;
                    Teleport = new SoundPlayer(@"TeleSound.wav");
                    Teleport.Play();
                    Player2.avartar2.Left = random.Next(300,800);
                    Player2.avartar2.Top = random.Next(100,600);
                    teleEffect.Location = Player2.avartar2.Location;
                }
                if (power.Width == 0)
                {
                     Player1.isPower1=false;

                }
            }
            
                increaseMana(power, mana);
            
        }
        void Unstoptable2(PictureBox mana, PictureBox power, PictureBox avartar)
        {
            if (Player2.isPower2 == true && power.Width > 0)
            {
                power.Width--;
                Invisible(avartar, obj1);
                Invisible(avartar, obj2);
                Invisible(avartar, obj3);
                Random random = new Random();

                if (avartar.Bounds.IntersectsWith(Player1.avartar1.Bounds))
                {
                    chooseyourcar.Controls.Remove(teleEffect);
                    this.Controls.Add(teleEffect);
                    teleEffect.Visible = true;
                    Teleport = new SoundPlayer(@"TeleSound.wav");
                    Teleport.Play();
                    Player1.avartar1.Left = random.Next(300, 800);
                    Player1.avartar1.Top = random.Next(100, 600);
                    teleEffect.Location = Player1.avartar1.Location;
                }
                if (power.Width == 0)
                {
                    Player2.isPower2 = false;

                }
            }

            increaseMana(power, mana);

        }

        bool isPower3, isPower4;
        void Luckycar(PictureBox avt,PictureBox power,PictureBox mana)
        {
            if (avt.Bounds.IntersectsWith(Luckybox.Bounds))
            {
                isPower3 = true;
                luckytime = new SoundPlayer(@"LuckySound.wav");
                luckytime.Play();
                Luckybox.Top = -1000;
            }
            if (avt.Bounds.IntersectsWith(Luckybox2.Bounds))
            {
                luckytime = new SoundPlayer(@"LuckySound.wav");
                luckytime.Play();
                isPower4 = true;
                Luckybox2.Top = -1000;
            }
            SetObjectPosition(Luckybox2, 7000, 8000, 250, 500);
            SetObjectPosition(Luckybox, 4000, 6000, 600, 800);
            Track(Luckybox);
            Track(Luckybox2);
            if (isPower3 == true&&Player1.avartar1==A2)
            {
                Freeze1(Player1.mana1,Player1.power1);
            }
            if (isPower3 == true && Player2.avartar2 == A2)
            {
                Freeze2(Player2.mana2, Player2.power2);
            }
            if (isPower4 == true&& Player1.avartar1 == A2)
            {
                Unstoptable1(Player1.mana1, Player1.power1,avt);
            }
            if (isPower4 == true && Player2.avartar2 == A2)
            {
                Unstoptable2(Player2.mana2, Player2.power2, avt);
            }
            if (power.Width==0)
            {
                increaseMana(power,mana);
                isPower3 = false;
                isPower4 = false;
            }
        }



        //random image for each obj
        PictureBox temp = new PictureBox();
        void changePosition(PictureBox obj)
        {
            if (obj.Top < -200 && obj2.Top < -200)
            {
                temp.Image = obj.Image;
                obj.Image = obj2.Image;
                obj2.Image = temp.Image;
            }
        }
        //Set object random
        private void SetObjectPosition(PictureBox obj, int topMin, int topMax, int leftMin, int leftMax)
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


        //Just make a picturebox look good
        private void Form2_Load(object sender, EventArgs e)
        {
            A1.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, A1.Width,
          A1.Height, 500, 500));
            A2.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, A2.Width,
         A2.Height, 500, 500));
            A3.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, A3.Width,
        A3.Height, 500, 500));
            teleEffect.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, teleEffect.Width,
       teleEffect.Height, 500, 500));
            Luckybox.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Luckybox.Width,
       Luckybox.Height, 500, 500));
            Luckybox2.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Luckybox2.Width,
      Luckybox2.Height, 500, 500));
        }

       
        //Every key press
       
        bool clickA1=false, clickA2=false, clickA3=false;
        private void Gameplay_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Power
            if (e.KeyChar == 'q'&&isgamestart)
            {
                Player1.isPower1 = true;
                if (Power1.Width == 150 && IsA3||Power1.Width==150&&IsA2&&isPower3)
                {
                    freeze = new SoundPlayer(@"FreezeSound.wav");
                    freeze.Play();

                }
               
            }

            if (e.KeyChar == '/'&&isgamestart)
            {
                Player2.isPower2 = true;
                if (Power2.Width==150&&IsA3 || Power1.Width == 150 && IsA2 && isPower3)
                {
                    freeze = new SoundPlayer(@"FreezeSound.wav");
                    freeze.Play();
                   
                }
                
            }
            
            //Selection
            if (e.KeyChar == 'd' && Select.Location.X < 608)
            {
                click = new SoundPlayer(@"click.wav");
                click.Play();
                Select.Left += 100;
            }
            if (e.KeyChar == 'a' && Select.Location.X > 408)
            {
                click = new SoundPlayer(@"click.wav");
                click.Play();
                Select.Left -= 100;
            }

          
            if (e.KeyChar == 'v' && Select.Location.X == 408 && clickA1 == false)
            {
                selected = new SoundPlayer(@"Selected.wav");
                selected.Play();    
                IsA1 = true;
                clickA1= true;
                this.Controls.Add(A1);
                Resumebutton.Text = "Resume";
                //1player
                if (Player.is1player == true)
                {
                    Player2.avartar2 = A1;
                    A1.BringToFront();
                    A3.Left = 2000;
                    A2.Left = 2000;
                    Select.Visible = false;
                    chooseyourcar.Left = 2000;
                    clickA2 = true;
                    clickA3 = true;
                    Startbutton.Visible = true;
                    
                }

                //2player
                if (Player.is2player == true )
                {
                    Selected.Location = Select.Location;
                    
                    Selected.Visible = true;
                    
                    if (clickA2==false&&clickA3==false)
                    {

                        Player1.avartar1 = A1;
                       
                    }
                    else
                    {
                        Player2.avartar2 = A1;
                       
                        Select.Visible = false;
                        Selected.Visible = false;
                        chooseyourcar.Controls.Remove(A1);
                        chooseyourcar.Controls.Remove(A2);
                        chooseyourcar.Controls.Remove(A3);
                        A1.BringToFront();
                        A2.BringToFront();
                        A3.BringToFront();
                        chooseyourcar.Left = 2000;
                       
                        if (clickA2 == true)
                        {
                            PictureBox temp = new PictureBox();
                            temp.Location = A1.Location;
                            A1.Location = A2.Location;
                            A2.Location = temp.Location;
                        }
                        if (clickA3 == true)
                        {
                            PictureBox temp = new PictureBox();
                            temp.Location = A1.Location;
                            A1.Location = A3.Location;
                            A3.Location = temp.Location;
                        }
                        checkAcar();
                        Startbutton.Visible = true;
                    }
                }

            }

            
            if (e.KeyChar == 'v' && Select.Location.X == 508&&clickA2==false)
            {
                selected = new SoundPlayer(@"Selected.wav");
                selected.Play();
                IsA2 = true;
                clickA2 = true;
                this.Controls.Add(A2);
                Resumebutton.Text = "Resume";
                //1player
                if (Player.is1player == true)
                {
                    Player2.avartar2= A2;
                    A2.BringToFront();
                    A1.Left = 2000;
                    A3.Left = 2000;
                    clickA3 = true;
                    clickA1 = true;
                    Select.Visible = false;
                    chooseyourcar.Left = 2000;
                    Startbutton.Visible = true;
                }

                //2player
                if (Player.is2player == true )
                {

                    Selected.Location = Select.Location;
                    
                    Selected.Visible = true;
                    
                    if (clickA1==false&&clickA3==false)
                    {

                        Player1.avartar1 = A2;
                       
                    }
                    else
                    {
                        Player2.avartar2 = A2;
                        
                        Select.Visible = false;
                        Selected.Visible = false;
                        chooseyourcar.Controls.Remove(A1);
                        chooseyourcar.Controls.Remove(A2);
                        chooseyourcar.Controls.Remove(A3);
                        A1.BringToFront();
                        A2.BringToFront();
                        A3.BringToFront();
                        chooseyourcar.Left = 2000;
                        if (clickA3 == true)
                        {
                            PictureBox temp = new PictureBox();
                            temp.Location = A2.Location;
                            A2.Location = A3.Location;
                            A3.Location = temp.Location;
                        }
                        checkAcar();
                        Startbutton.Visible = true;
                    }

                }
            }


            if (e.KeyChar == 'v' && Select.Location.X == 608&&clickA3 == false)
            {
                selected = new SoundPlayer(@"Selected.wav");
                selected.Play();
                IsA3 = true;
                clickA3= true;
                this.Controls.Add(A3);
                Resumebutton.Text = "Resume";
                //1player
                if (Player.is1player == true)
                {
                    Player2.avartar2 = A3;
                    A3.BringToFront() ;
                    A1.Left = 2000;
                    A2.Left = 2000;
                    clickA1= true;
                    clickA2 = true;
                    Select.Visible = false;
                    chooseyourcar.Left=2000;
                    Startbutton.Visible = true;
                }

                //2player
                if (Player.is2player == true )
                {

                    Selected.Location = Select.Location;
                    
                    Selected.Visible = true;
                    

                    if (clickA2==false&&clickA1==false)
                    {

                        Player1.avartar1=A3;
                       
                    }
                    else
                    {
                        Player2.avartar2= A3;
                        Select.Visible = false;
                        Selected.Visible = false;
                        chooseyourcar.Controls.Remove(A1);
                        chooseyourcar.Controls.Remove(A2);
                        chooseyourcar.Controls.Remove(A3);
                        A1.BringToFront();
                        A2.BringToFront();
                        A3.BringToFront();
                        chooseyourcar.Left = 2000;
                        checkAcar();
                        Startbutton.Visible = true;
                    }
                }

            }
        }

        //a car crash with any object then gameover
        public void Crash(PictureBox carcrash, PictureBox obtacle)
        {

            if (carcrash.Bounds.IntersectsWith(obtacle.Bounds))
            {
                MXP.Ctlcontrols.stop();
                if (carcrash == Player1.avartar1)
                {
                    playerwintext.Text = "Player2 WIN";
                }
                else
                {
                    playerwintext.Text = "Player1 WIN";
                }
                if (Player.is2player == true)
                {
                    playerwintext.Visible = true;
                }
                if (Player.is1player == true)
                {

                    Youlose.Text = "You lose";
                    Youlose.Visible= true;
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

        //Reset all the present position to default position and some logic
        void Resetgame()
        {
            teleEffect.Visible= false;
            freezeEffect.Visible= false;
            isgameover = false;
            Player1.avartar1 = new PictureBox();
            Player2.avartar2 = new PictureBox();
            Player1.mana1.Width = 0;
            Player2.mana2.Width = 0;
            Player1.power1.Width = 150;
            Player2.power2.Width = 150;
            Player.score = 0;
            speedtrack = 10;
            Player1.Player1speed = 15;
            Player2.Player2speed = 15;
            ExitToMain.Enabled = true;
            playerwintext.Visible = false;
            IsA1 = false;
            IsA2 = false;
            IsA3 = false;
            A1.Enabled = true;
            A2.Enabled = true;
            A3.Enabled = true;
            clickA1 = false; clickA2 = false; clickA3 = false;
            Luckybox.Left = 509; Luckybox.Top = -200;
            Luckybox2.Left = 805; Luckybox2.Top = -100;
            obj1.Left = 359; obj1.Top = -150; obj2.Left = 783; obj2.Top = -300; obj3.Left = 587; obj3.Top = -200;
            line1.Left = line2.Left = line3.Left = line4.Left = 578; line1.Top = 0; line2.Top = 200; line3.Top = 400; line4.Top = 600;
            Resumebutton.Enabled = false;
            Player1.isPower1 = false;
            Player2.isPower2 = false;
            Game_Time.Enabled = false;
            isgamestart= false; 
            Youlose.Visible = false;
        }

        //every button click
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
        bool isgamestart;
        private void Startbutton_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            isgamestart = true;
            Game_Time.Enabled = true;
            Startbutton.Visible = false;
            ResumeTable.Enabled = true;
            ExitToMain.Enabled = false;
            this.Focus();
            MusicInGame = new SoundPlayer(@"MusicInGame.wav");
            MusicInGame.PlayLooping();
            MXP.Ctlcontrols.stop();
            bg =true;
            if (bg == true)
            {
                MusicInGame.Stop();
                bg = false;
            }
            MXP.Ctlcontrols.play();
        }
        private void Continue_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            Game_Time.Start();
            ResumeTable.Visible = false;
        }

        //Exit game_time screen and go to chooseyourcar screen
        private void Exit_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            MXP.Ctlcontrols.stop();
            Resetgame();
            // Hide the resume table
            ResumeTable.Visible = false;

            // Disable the resume table to prevent focus and sounds
            ResumeTable.Enabled = false;

            // Remove cars from the game screen
            this.Controls.Remove(A1);
            this.Controls.Remove(A2);
            this.Controls.Remove(A3);

            // Add the cars back to the chooseyourcar screen at their initial locations
            chooseyourcar.Controls.Add(A1);
            chooseyourcar.Controls.Add(A2);
            chooseyourcar.Controls.Add(A3);
        
            A1.Left = 431;
            A1.Top = 500;
            A2.Left = 531;
            A2.Top = 500;
            A3.Left = 631;
            A3.Top = 500;
            Select.SendToBack();
            Selected.SendToBack();
            // Reset other necessary components or variables to their initial state
            Select.Visible = true;
            chooseyourcar.Location = new Point(-8, -8);

            // Set focus to another control to prevent accidental interaction with the disabled ResumeTable
            this.Focus();
        }

        //Exit screen chooseyourcar to main screen
        private void ExitToMain_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            Main.Visible = true;
            Selected.Left = -100;         
            
        }

        //gameplay mode
        private void button1player_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            Player.is1player = true;
            Player.is2player = false;
            Main.Visible=false;
            Score.Visible = true;
            panel1.Visible = false;
        }
        private void button2player_Click(object sender, EventArgs e)
        {
            click = new SoundPlayer(@"click.wav");
            click.Play();
            Player.is2player = true;
            Player.is1player = false;
            Main.Visible = false;
            Score.Visible = false;
            panel1.Visible=true;
            
        }

            // To make 2 player car can visible if 2 car intersect
            void checkIntersect()
            {
                //check left and right
                if (Player1.avartar1.Location.X < Player2.avartar2.Location.X && Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    Player1.goright1 = false;
                    Player2.goleft2 = false;
                }
                else if (Player1.avartar1.Location.X > Player2.avartar2.Location.X && Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    Player1.goleft1 = false;
                    Player2.goright2 = false;
                }

                //check top and down
                if (Player1.avartar1.Location.Y < Player2.avartar2.Location.Y && Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    Player1.godown1 = false;
                    Player2.goup2 = false;
                }
                else if (Player1.avartar1.Location.Y > Player2.avartar2.Location.Y && Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    Player1.goup1 = false;
                    Player2.godown2 = false;
                }
            }

                //Check if player move so button resume's enable =false, so the player can move
                bool isResume;
                void checkisResume()
                {
                    if (isResume == true)
                    {
                        Resumebutton.Enabled = true;
                    }
                    else if (isResume == false)
                    {
                        Resumebutton.Enabled = false;
                    }
                }

            // Set up when the player make key down to move
            private void Form2_KeyDown(object sender, KeyEventArgs e)
            {
                //Player1
                if (Player1.avartar1.Location.X < Player2.avartar2.Location.X || !Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    if (e.KeyCode == Keys.A)
                    {
                        Player1.goleft1 = true;

                    }
                }

                if (Player1.avartar1.Location.X > Player2.avartar2.Location.X || !Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    if (e.KeyCode == Keys.D)
                    {
                        Player1.goright1 = true;


                    }
                }

                if (Player1.avartar1.Location.Y < Player2.avartar2.Location.Y || !Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    if (e.KeyCode == Keys.W)
                    {
                        Player1.goup1 = true;

                    }
                }

                if (Player1.avartar1.Location.Y > Player2.avartar2.Location.Y || !Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    if (e.KeyCode == Keys.S)
                    {
                        Player1.godown1 = true;

                    }
                }


                //Player2
                if (Player1.avartar1.Location.X > Player2.avartar2.Location.X || !Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    if (e.KeyCode == Keys.Left)
                    {
                        Player2.goleft2 = true;
                        isResume=false;
                    }
                }

                if (Player1.avartar1.Location.X < Player2.avartar2.Location.X || !Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    if (e.KeyCode == Keys.Right)
                    {
                        Player2.goright2 = true;
                        isResume =false;
                    }
                }

                if (Player1.avartar1.Location.Y > Player2.avartar2.Location.Y || !Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    if (e.KeyCode == Keys.Up)
                    {
                        Player2.goup2 = true;
                        isResume = false;
                    }
                }

                if (Player1.avartar1.Location.Y < Player2.avartar2.Location.Y || !Player1.avartar1.Bounds.IntersectsWith(Player2.avartar2.Bounds))
                {
                    if (e.KeyCode == Keys.Down)
                    {
                        Player2.godown2 = true;
                        isResume = false;
                    }

                }
            }
        // Set when the player is not make key down(key up)
        private void Form2_KeyUp(object sender, KeyEventArgs e)
            {
                //Player1
                if (e.KeyCode == Keys.A)
                {
                    Player1.goleft1 = false;

                }
                if (e.KeyCode == Keys.D)
                {
                    Player1.goright1 = false;

                }
                if (e.KeyCode == Keys.W)
                {
                    Player1.goup1 = false;

                }

                if (e.KeyCode == Keys.S)
                {
                    Player1.godown1 = false;

                }

                //Player2
                if (e.KeyCode == Keys.Left)
                {
                    Player2.goleft2 = false;
                     isResume = true;
                }

                if (e.KeyCode == Keys.Right)
                {
                    Player2.goright2 = false;
                     isResume = true;
                }
                if (e.KeyCode == Keys.Up)
                {
                    Player2.goup2 = false;
                     isResume = true;
                }

                if (e.KeyCode == Keys.Down)
                {
                    Player2.godown2 = false;
                     isResume = true;
                }
            }
        
    }
}
