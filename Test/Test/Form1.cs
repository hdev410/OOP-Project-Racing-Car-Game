using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
namespace Play_Mutiple_Sounds_MOO_ICT
{
    public partial class Form1 : Form
    {
        SoundPlayer backgroundMusic;
        SoundPlayer laserSound;
        bool bgPlaying = false;
        public Form1()
        {
            InitializeComponent();
            // set up the media player
            MXP.URL = @"bg_music_mediaplayer.mp3";
            MXP.settings.playCount = 9999; // repeating the music when it ends
            MXP.Ctlcontrols.stop();
            MXP.Visible = false;
        }
        private void PlayLaserSound(object sender, EventArgs e)
        {
            laserSound = new SoundPlayer(@"laserSound.wav");
            laserSound.Play();
        }
        private void PlayBackgroundSoundPlayer(object sender, EventArgs e)
        {
            backgroundMusic = new SoundPlayer(@"bg_music.wav");
            backgroundMusic.PlayLooping();
            MXP.Ctlcontrols.stop(); // stop the media player
            bgPlaying = true; // set playing to true
        }
        private void PlayMediaPlayer(object sender, EventArgs e)
        {
            if (bgPlaying == true)
            {
                backgroundMusic.Stop();
                bgPlaying = false;
            }
            MXP.Ctlcontrols.play();
        }
    }
}