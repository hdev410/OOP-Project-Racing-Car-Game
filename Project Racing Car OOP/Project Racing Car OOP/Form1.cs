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

namespace Project_Racing_Car_OOP
{
    public partial class CarRacing : Form
    {
        public CarRacing()
        {

            InitializeComponent();

        }


        public class Playercar
        {
            public static bool isPower;
            static public int Powertime = 300;
            static public int fuel = 0;
            static public int score = 0;
            static public int carspeed = 20;
            static public bool goleft, goright, godown, goup;

            static public void DirectionMove(PictureBox A)
            {
                if (goleft == true && A.Left > 10)
                    A.Left -= carspeed;
                if (goright == true && A.Left < 600)
                    A.Left += carspeed;
                if (goup == true && A.Top > 0)
                    A.Top -= carspeed;
                if (godown == true && A.Top < 600)
                    A.Top += carspeed;
            }
            
            //increase fuel after the power time is gone
            static public void increasefuel()
            {
                if (Powertime == 0)
                {
                   
                    
                    fuel++;
                    if (fuel == 500)
                    {
                        Powertime = 300;
                        fuel = 0;
                    }
                }
            }
             //check if the user choose car, that car can be move
             static public void MoveAcar(bool IsA, PictureBox isA)
            {
                if (IsA == true) Playercar.DirectionMove(isA);
            }
            //the level for the player
            static public void Level()
            {
                if (score >= 2000)
                {
                    Trackcar.speedtrack = 20;

                }
                if (score >= 4000) Trackcar.speedtrack = 30;
            }
        }

        
        class carA4 : Playercar
        {
           
            static public void Invisible(PictureBox Explosion,PictureBox carcrash, PictureBox obtacle)
            {

                if (carcrash.Bounds.IntersectsWith(obtacle.Bounds))
                {
                        
                        Explosion.Location = carcrash.Location;
                        Explosion.Visible = true;
                        obtacle.Left = 3000;
                       
                }
                

            }
            static public void unstopttable(PictureBox explowsion,PictureBox Acar, PictureBox O)
            {

                if (isPower == true && Powertime > 0 )
                {
                    Powertime--;
                    Invisible(explowsion,Acar, O);
                    Invisible(explowsion,Acar, O);
                    Invisible(explowsion,Acar, O);
                    if (Powertime == 0)
                    {
                        isPower = false;
                        
                    }
                    
                }

                increasefuel();
            }


        }
        public class carA3 : Playercar
        {

            static public void frezee()
            {

                int speedfrezee;
                if (isPower == true && Powertime > 0)
                {
                    Powertime--;
                    
                    Trackcar.speedtrack = 5;
                    if (Powertime == 0)
                    {
                        Trackcar.speedtrack = 10;
                        isPower = false;
                    }
                  
                }
                increasefuel();
            }
        }

        class carA1 : Playercar
        {
            
        }
        
        class carA2 : Playercar
        {
            
        }
       
        //a car crash with any object then gameover
        public void Crash(bool Carcrash, PictureBox carcrash, PictureBox obtacle)
        {

            if (Carcrash == true && carcrash.Bounds.IntersectsWith(obtacle.Bounds))
            {
                  
                   gameOver();
            }

        }
        //Start button
        private void Startbutton_Click(object sender, EventArgs e)
        {
            
            gameStart();
        }

        //Track move
        class Trackcar {
            static public int speedtrack = 10;
            static public void Track(PictureBox Track)
            {

                if (Track.Top < 700)
                {
                    Track.Top += speedtrack;
                }
                else
                {
                    Track.Top = -400;
                }
            }
        }
       
        bool isPower3,isPower4;
        public void GameEvent_Tick(object sender, EventArgs e)
        {
           
            checkisResume();
            //Score
            Playercar.score++;
            ScoreCount.Text = "Score: " + Playercar.score;

            //Move CarPlayer
            Playercar.MoveAcar(IsA1, A1);
            Playercar.MoveAcar(IsA2, A2);
            Playercar.MoveAcar(IsA3, A3);
            Playercar.MoveAcar(IsA4, A4);

            
            //Move Track
            Trackcar.Track(Track1);
            Trackcar.Track(Track2);
            Trackcar.Track(Track3);
            Trackcar.Track(Track4);
            Trackcar.Track(Object1);
            Trackcar.Track(Object2);
            Trackcar.Track(Object3);
            SetObjectPosition(Object1, 300, 760, 10, 150);
            SetObjectPosition(Object2, 200, 550, 200, 400);
            SetObjectPosition(Object3, 200, 800, 450, 550);

            //Power
            if (IsA3) carA3.frezee();
            if (IsA4)
            {
                carA4.unstopttable(Explosion, A4, Object1);
                carA4.unstopttable(Explosion, A4, Object2);
                carA4.unstopttable(Explosion, A4, Object3);
            }
            
            if(IsA2)
            {
               
                
                if (A2.Bounds.IntersectsWith(Luckybox.Bounds)) 
                {
                    isPower3 = true;
                    
                    Luckybox.Top = -1000;
                }
                if (A2.Bounds.IntersectsWith(Luckybox2.Bounds))
                {
                    isPower4 = true;
                    Luckybox2.Top = -1000;
                }
                SetObjectPosition(Luckybox2, 7000, 10000, 10, 500);
                SetObjectPosition(Luckybox,4000,6000, 10, 2000);
                Trackcar.Track(Luckybox);
                Trackcar.Track(Luckybox2);
                if (isPower3 == true)
                {
                    carA3.frezee();
                }
                if( isPower4 == true)
                {
                    carA4.unstopttable(Explosion, A2, Object1);
                    carA4.unstopttable(Explosion, A2, Object2);
                    carA4.unstopttable(Explosion, A2, Object3);
                }
                if (Playercar.Powertime == 0)
                {
                    Playercar.increasefuel();
                    isPower3 = false;
                    isPower4 = false;
                }

            }
            //the car crash with the object
                Crash(IsA1, A1, Object1);
                Crash(IsA1, A1, Object2);
                Crash(IsA1, A1, Object3);

                Crash(IsA2, A2, Object1);
                Crash(IsA2, A2, Object2);
                Crash(IsA2, A2, Object3);

                Crash(IsA3, A3, Object1);
                Crash(IsA3, A3, Object2);
                Crash(IsA3, A3, Object3);

                Crash(IsA4, A4, Object1);
                Crash(IsA4, A4, Object2);
                Crash(IsA4, A4, Object3);
            
            Energy.Text = "PowerTime: " + Playercar.Powertime;
            PowerTime.Text = "Fuel: " + Playercar.fuel;
            Playercar.Level();

        }
        
        //Set object random
        private void SetObjectPosition(PictureBox obj, int topMin, int topMax, int leftMin, int leftMax)
        {
            if (obj.Top == -300)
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


        //status game event
        public void gameStart()
        {
            Luckybox.Top = -200;
            Luckybox2.Top = -200;

            Trackcar.speedtrack = 10;
            Playercar.score = 0;
            Playercar.fuel = 0;
            Playercar.Powertime = 300;
            Playercar.isPower = false;
            PowerTime.Visible = true;
            Energy.Visible = true;
            Resumebutton.Enabled = false;
            tableofresult.Visible = false;
            Resumebutton.Visible = true;
            ScoreCount.Enabled = true;
            ScoreCount.Visible = true;
            Startbutton.Visible = false;
            GameEvent.Enabled = true;
            Exitbutton.Visible = true;
            Resumebutton.Text = "Resume";
            isgameover = false;
        }
        bool isgameover;
        void gameOver()
        {

            ScorePrint.Text = "Your score: " + Playercar.score;
            ScoreCount.Visible = false;
            PowerTime.Visible = false;
            Energy.Visible = false;
            ScoreCount.Visible = false;
            GameEvent.Stop();
            tableofresult.Visible = true;
            Exitbutton.Visible = true;
            Resumebutton.Visible = true;
            Resumebutton.Enabled = true;
            SetThePosition();
            Resumebutton.Text=Exitbutton.Text;
            isgameover = true;
        }

        //SetthePosition for object and car
        void SetThePosition()
        {
            A1.Top = 300;
            A1.Left = 134;
            A2.Top = 300;
            A2.Left = 234;
            A3.Top = 300;
            A3.Left = 341;
            A4.Top = 300;
            A4.Left = 446;

            Track1.Top = -1100;
            Track2.Top = -800;
            Track3.Top = -500;
            Track4.Top = -200;

            Object1.Top = -200;
            Object2.Top = -400;
            Object3.Top = -320;

            Luckybox.Top = -200;
            Luckybox2.Top = -200;
        }
        //Options Choose your car
        bool IsA1, IsA2, IsA3, IsA4;
        private void A1_Click(object sender, EventArgs e)
        {
            A2.Left = 2000;
            A3.Left = 2000;
            A4.Left = 2000;

            A1.Location = new Point(300, 600);
            Startbutton.Visible = true;
            Title.Visible = false;
            IsA1 = true;
            IsA2 = false;
            IsA3 = false;
            IsA4 = false;
        }
        private void A2_Click(object sender, EventArgs e)
        {
            A1.Left = 2000;
            A3.Left = 2000;
            A4.Left = 2000;

            A2.Location = new Point(300, 600);
            Startbutton.Visible = true;
            Title.Visible = false;
            IsA2 = true;
            IsA1 = false;
            IsA3 = false;
            IsA4 = false;
        }
        private void A3_Click(object sender, EventArgs e)
        {
            A2.Left = 2000;
            A1.Left = 2000;
            A4.Left = 2000;

            A3.Location = new Point(300, 600);
            Startbutton.Visible = true;
            Title.Visible = false;
            IsA3 = true;
            IsA1 = false;
            IsA2 = false;
            IsA4 = false;
        }
        private void A4_Click(object sender, EventArgs e)
        {
            A2.Left = 2000;
            A3.Left = 2000;
            A1.Left = 2000;

            A4.Location = new Point(300, 600);
            Startbutton.Visible = true;
            Title.Visible = false;
            IsA4 = true;
            IsA1 = false;
            IsA2 = false;
            IsA3 = false;

        }

       

        //Exit
        public void Exitbutton_Click(object sender, EventArgs e)
        {

            tableofresult.Visible = false;

            Exitbutton.Visible = false;
            Exitbutton.Enabled = true;
            A1.Visible = true;
            A2.Visible = true;
            A3.Visible = true;
            A4.Visible = true;
            Title.Visible = true;
            ResumeTable.Visible = false;
            Resumebutton.Visible = false;
            ScoreCount.Visible = false;
            Energy.Visible = false;
            PowerTime.Visible = false;

            SetThePosition();
        }

      
        //Set up key to enable a skill
        private void CarRacing_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'q')
            {
                Playercar.isPower = true;
            }
        }

       public void Resumebutton_Click(object sender, EventArgs e)
        {
            GameEvent.Stop();
            ResumeTable.Visible = true;
            if (isgameover == true)
            {
                Exitbutton_Click(sender,e);
            }
        }

        private void Continuebutton_Click(object sender, EventArgs e)
        {
            GameEvent.Start();
            ResumeTable.Visible = false;
        }

        // Set up key to move car

        private void CarRacing_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                Playercar.goleft = false;
                isResume = true;
            }
                
            if (e.KeyCode == Keys.Right)
            {
                Playercar.goright = false;
                isResume = true;
            }
              
            if (e.KeyCode == Keys.Up)
            {
                Playercar.goup = false;
                isResume = true;
            }
               
            if (e.KeyCode == Keys.Down)
            {
                Playercar.godown = false;
                isResume = true;
            }
               
        }

        private void CarRacing_KeyDown(object sender, KeyEventArgs e)
        {
            
                if (e.KeyCode == Keys.Left) 
                {
                    Playercar.goleft = true;
                    isResume = false;
                }
                   
                if (e.KeyCode == Keys.Right) 
                {
                    Playercar.goright = true;
                    isResume = false;
                }
                   
                if (e.KeyCode == Keys.Up)
                {
                    Playercar.goup = true;
                    isResume = false;
                }
                   
                if (e.KeyCode == Keys.Down)
                {
                    Playercar.godown = true;
                    isResume = false;
                }
        }

        bool isResume= false;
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
    }
}
