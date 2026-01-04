using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.IO;

namespace virüsantivirüs
{
    public partial class Form1 : Form
    {
        // Veritabanını belleğe bir kez yüklüyoruz ki her dosyada tekrar okunmasın (Performans için)
        string dbPath = "virus_db.txt";

        public Form1()
        {
            InitializeComponent();
            // Program başladığında veritabanı yoksa boş bir tane oluşturalım ki hata vermesin
            if (!File.Exists(dbPath))
            {
                File.WriteAllText(dbPath, "");
            }
        }

        public string GenerateHash(string path)
        {
            try
            {
                using (MD5 md5 = MD5.Create())
                {
                    using (FileStream stream = File.OpenRead(path))
                    {
                        byte[] hashBytes = md5.ComputeHash(stream);
                        return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                    }
                }
            }
            catch { return null; } // Dosya okunamazsa null dön
        }

        void ScanFile(string filePath)
        {
            string fileHash = GenerateHash(filePath);
            if (fileHash == null) return;

            string[] virusDb = File.ReadAllLines(dbPath);

            if (virusDb.Contains(fileHash))
            {
                listBoxResults.Items.Add("[TEHLİKE] " + Path.GetFileName(filePath));
                listBoxResults.ForeColor = Color.Red;
            }
            else
            {
                listBoxResults.Items.Add("[TEMİZ] " + Path.GetFileName(filePath));
            }
        }

        void ScanFolder(string folderPath)
        {
            try
            {
                string[] allFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
                progressBar1.Maximum = allFiles.Length;
                progressBar1.Value = 0;

                foreach (string file in allFiles)
                {
                    label1.Text = "Taranıyor: " + Path.GetFileName(file);
                    ScanFile(file);
                    progressBar1.Value++;
                    Application.DoEvents(); // Arayüzün donmasını engeller
                }
                label1.Text = "Tarama Tamamlandı!";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // DOSYA TARA BUTONU (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                listBoxResults.Items.Clear();
                ScanFile(ofd.FileName);
            }
        }

        // KLASÖR TARA BUTONU (button2)
        private void button2_Click_(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                listBoxResults.Items.Clear();
                ScanFolder(fbd.SelectedPath);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }
    }
}