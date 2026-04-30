using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1131418_杜語喬_WAVPlayer
{
    public partial class frmWAVP : Form
    {
        SoundPlayer player;

        public frmWAVP()
        {
            InitializeComponent();
        }

        private bool IsValidAudioFile()
        {
            // 檢查路徑是否為空
            if (string.IsNullOrWhiteSpace(txtPath.Text))
            {
                MessageBox.Show("請放入有效音檔", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 檢查檔案是否存在
            if (!File.Exists(txtPath.Text))
            {
                MessageBox.Show("請放入有效音檔", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 檢查檔案副檔名是否為 .wav
            string extension = Path.GetExtension(txtPath.Text).ToLower();
            if (extension != ".wav")
            {
                MessageBox.Show("請放入有效音檔", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (!IsValidAudioFile())
                return;

            try
            {
                player = new SoundPlayer();  // 建立播放器物件
                player.SoundLocation = txtPath.Text;
                // 指定音效所在路徑檔名
                player.Load();
                player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("播放音檔時發生錯誤：" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            this.ofdWAVFile.Filter = "WAV Files(.wav)|*.wav";
            if (this.ofdWAVFile.ShowDialog()==DialogResult.OK)
            {
                this.txtPath.Text = this.ofdWAVFile.FileName;
            }
        }

        private void btnLoop_Click(object sender, EventArgs e)
        {
            if (!IsValidAudioFile())
                return;

            try
            {
                player = new SoundPlayer(txtPath.Text);
                player.PlayLooping();
            }
            catch (Exception ex)
            {
                MessageBox.Show("播放音檔時發生錯誤：" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!IsValidAudioFile())
                return;

            try
            {
                //player.Stop();
                FileStream fsWAV = new FileStream(txtPath.Text, FileMode.Open);
                // 使用檔案串流建立物件
                SoundPlayer player3 = new SoundPlayer(fsWAV);
                player3.Stop();
                fsWAV.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("停止播放時發生錯誤：" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmWAVP_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("確定要關閉應用程式嗎？", "關閉確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
          if (result == DialogResult.No)
            {
                e.Cancel = true; // 取消關閉
            }
        }
    }
}
