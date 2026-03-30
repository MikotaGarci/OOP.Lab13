using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab13
{
    public partial class Form1 : Form
    {
        // Елементи інтерфейсу
        ComboBox cmbDrives;
        TextBox txtPath, txtFilterDir, txtFilterFile;
        ListBox lstDirs, lstFiles;
        RichTextBox txtInfo, txtPreview;
        PictureBox picPreview;

        string currentPath = "";

        public Form1()
        {
            this.Text = "Лабораторна 13 - Файловий менеджер";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            InitUI();
            LoadDrives();
        }

        private void InitUI()
        {
            // Панель дисків і шляху
            Label lblDrive = new Label() { Text = "Диск:", Left = 10, Top = 15, Width = 40 };
            cmbDrives = new ComboBox() { Left = 50, Top = 12, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDrives.SelectedIndexChanged += CmbDrives_SelectedIndexChanged;

            Label lblPath = new Label() { Text = "Шлях:", Left = 160, Top = 15, Width = 40 };
            txtPath = new TextBox() { Left = 200, Top = 12, Width = 650, ReadOnly = true };

            Button btnUp = new Button() { Text = "Вгору", Left = 860, Top = 10, Width = 100 };
            btnUp.Click += BtnUp_Click;

            // Списки папок і файлів
            Label lblDirs = new Label() { Text = "Каталоги (Фільтр: *. назва):", Left = 10, Top = 45, Width = 200 };
            txtFilterDir = new TextBox() { Left = 10, Top = 65, Width = 300, Text = "*" };
            txtFilterDir.TextChanged += (s, e) => LoadDirectory(currentPath);
            lstDirs = new ListBox() { Left = 10, Top = 90, Width = 300, Height = 500 };
            lstDirs.DoubleClick += LstDirs_DoubleClick;
            lstDirs.SelectedIndexChanged += LstDirs_SelectedIndexChanged;

            Label lblFiles = new Label() { Text = "Файли (Фільтр: *. назва):", Left = 320, Top = 45, Width = 200 };
            txtFilterFile = new TextBox() { Left = 320, Top = 65, Width = 300, Text = "*.*" };
            txtFilterFile.TextChanged += (s, e) => LoadDirectory(currentPath);
            lstFiles = new ListBox() { Left = 320, Top = 90, Width = 300, Height = 500 };
            lstFiles.SelectedIndexChanged += LstFiles_SelectedIndexChanged;

            // Панель властивостей і попереднього перегляду
            Label lblInfo = new Label() { Text = "Властивості:", Left = 630, Top = 45, Width = 100 };
            txtInfo = new RichTextBox() { Left = 630, Top = 65, Width = 330, Height = 200, ReadOnly = true };

            Label lblPreview = new Label() { Text = "Перегляд вмісту (Текст/Фото):", Left = 630, Top = 275, Width = 200 };
            txtPreview = new RichTextBox() { Left = 630, Top = 295, Width = 330, Height = 295, ReadOnly = true, Visible = false };
            picPreview = new PictureBox() { Left = 630, Top = 295, Width = 330, Height = 295, SizeMode = PictureBoxSizeMode.Zoom, Visible = false };

            this.Controls.AddRange(new Control[] { lblDrive, cmbDrives, lblPath, txtPath, btnUp, lblDirs, txtFilterDir, lstDirs, lblFiles, txtFilterFile, lstFiles, lblInfo, txtInfo, lblPreview, txtPreview, picPreview });
        }


        // Завантаження дисків
        private void LoadDrives()
        {
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                if (drive.IsReady)
                    cmbDrives.Items.Add(drive.Name);
            }
            if (cmbDrives.Items.Count > 0) cmbDrives.SelectedIndex = 0;
        }

        private void CmbDrives_SelectedIndexChanged(object sender, EventArgs e)
        {
            string driveName = cmbDrives.SelectedItem.ToString();
            DriveInfo drive = new DriveInfo(driveName);

            txtInfo.Text = $"=== ІНФОРМАЦІЯ ПРО ДИСК ===\n" +
                           $"Назва: {drive.Name}\n" +
                           $"Формат: {drive.DriveFormat}\n" +
                           $"Тип: {drive.DriveType}\n" +
                           $"Об'єм: {drive.TotalSize / (1024 * 1024 * 1024)} GB\n" +
                           $"Вільно: {drive.TotalFreeSpace / (1024 * 1024 * 1024)} GB\n" +
                           $"Мітка: {drive.VolumeLabel}";

            LoadDirectory(drive.Name);
        }


        // Навігація та фільтрація
        private void LoadDirectory(string path)
        {
            if (string.IsNullOrEmpty(path)) return;

            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(path);
                if (!dirInfo.Exists) return;

                lstDirs.Items.Clear();
                lstFiles.Items.Clear();

                string dirFilter = string.IsNullOrWhiteSpace(txtFilterDir.Text) ? "*" : txtFilterDir.Text;
                DirectoryInfo[] dirs = dirInfo.GetDirectories(dirFilter);
                foreach (var d in dirs)
                {
                    if (!d.Attributes.HasFlag(FileAttributes.Hidden) && !d.Attributes.HasFlag(FileAttributes.System))
                        lstDirs.Items.Add(d.Name);
                }

                string fileFilter = string.IsNullOrWhiteSpace(txtFilterFile.Text) ? "*.*" : txtFilterFile.Text;
                FileInfo[] files = dirInfo.GetFiles(fileFilter);
                foreach (var f in files)
                {
                    if (!f.Attributes.HasFlag(FileAttributes.Hidden) && !f.Attributes.HasFlag(FileAttributes.System))
                        lstFiles.Items.Add(f.Name);
                }

                currentPath = path;
                txtPath.Text = path;
                picPreview.Visible = false;
                txtPreview.Visible = false;
            }
            catch (UnauthorizedAccessException)
            {
                // Ігноруємо папки, до яких немає доступу
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void LstDirs_DoubleClick(object sender, EventArgs e)
        {
            if (lstDirs.SelectedItem != null)
            {
                string newPath = Path.Combine(currentPath, lstDirs.SelectedItem.ToString());
                LoadDirectory(newPath);
            }
        }

        private void BtnUp_Click(object sender, EventArgs e)
        {
            DirectoryInfo parent = Directory.GetParent(currentPath);
            if (parent != null)
                LoadDirectory(parent.FullName);
        }

        // Властивості каталогів та файлів
        private void LstDirs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDirs.SelectedItem == null) return;

            string fullPath = Path.Combine(currentPath, lstDirs.SelectedItem.ToString());
            DirectoryInfo dirInfo = new DirectoryInfo(fullPath);

            txtInfo.Text = $"=== ВЛАСТИВОСТІ КАТАЛОГУ ===\n" +
                           $"Назва: {dirInfo.Name}\n" +
                           $"Створено: {dirInfo.CreationTime}\n" +
                           $"Остання зміна: {dirInfo.LastWriteTime}\n" +
                           $"Атрибути: {dirInfo.Attributes}";
        }

        private void LstFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem == null) return;

            string fullPath = Path.Combine(currentPath, lstFiles.SelectedItem.ToString());
            FileInfo fileInfo = new FileInfo(fullPath);

            txtInfo.Text = $"=== ВЛАСТИВОСТІ ФАЙЛУ ===\n" +
                           $"Назва: {fileInfo.Name}\n" +
                           $"Розширення: {fileInfo.Extension}\n" +
                           $"Розмір: {fileInfo.Length / 1024} KB\n" +
                           $"Створено: {fileInfo.CreationTime}\n" +
                           $"Атрибути безпеки: {fileInfo.Attributes}";

            PreviewFile(fullPath, fileInfo.Extension.ToLower());
        }

        // Перегляд вмісту
        private void PreviewFile(string path, string extension)
        {
            picPreview.Visible = false;
            txtPreview.Visible = false;

            try
            {
                if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".bmp")
                {
                    picPreview.Image = Image.FromFile(path);
                    picPreview.Visible = true;
                }
                else if (extension == ".txt" || extension == ".log" || extension == ".cs" || extension == ".xml")
                {
                    txtPreview.Text = File.ReadAllText(path);
                    txtPreview.Visible = true;
                }
            }
            catch
            {
                // Якщо файл не вдалося відкрити
            }
        }
    }
}