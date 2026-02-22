using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Desktop
{
    public partial class Window2 : Window
    {
        private string currentPhotoPath;
        public BitmapImage UserPhoto { get; private set; }

        public Window2()
        {
            InitializeComponent();
            Loaded += Window2_Loaded;
        }

        private void Window2_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPhoto();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Войти_Click(object sender, RoutedEventArgs e)
        {
            Window6 createTaskWindow = new Window6();

            Window6.TaskCreated += (newTask) =>
            {
                Window5 mainWindow = new Window5();
                mainWindow.AddNewTask(newTask);

                if (UserPhoto != null)
                {
                    mainWindow.SetUserPhoto(UserPhoto);
                }

                mainWindow.Show();
                this.Close();
            };

            createTaskWindow.Show();
        }

        private void ChangePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            ChangeUserPhoto();
        }

        //выбор нового фото
        private void ChangeUserPhoto()
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";
                openFileDialog.FilterIndex = 1;
                openFileDialog.Title = "Выберите фотографию";

                bool? result = openFileDialog.ShowDialog();

                if (result == true)
                {
                    string selectedImagePath = openFileDialog.FileName;

                    if (!System.IO.File.Exists(selectedImagePath))
                    {
                        MessageBox.Show("Выбранный файл не существует!", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (LoadAndDisplayImage(selectedImagePath))
                    {
                        SavePhotoPath(selectedImagePath);
                        MessageBox.Show("Фотография успешно изменена!", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Выбор фотографии отменен.", "Информация",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выборе фотографии: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //загрузка и отобнажение фото
        private bool LoadAndDisplayImage(string imagePath)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath);//путь
                bitmap.CacheOption = BitmapCacheOption.OnLoad;//загрузка в память
                bitmap.EndInit();

                if (UserPhotoImage != null)
                {
                    UserPhotoImage.Source = bitmap;
                    currentPhotoPath = imagePath;
                    UserPhoto = bitmap;
                    return true;
                }
                else
                {
                    MessageBox.Show("Элемент для отображения фото не найден!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        //фото по умолчанию
        private void LoadDefaultPhoto()
        {
            try
            {
                string defaultPhotoPath = "фото_умолч.jpg";

                if (System.IO.File.Exists(defaultPhotoPath))
                {
                    LoadAndDisplayImage(defaultPhotoPath);
                }
                else
                {

                    MessageBox.Show("Файл фото_умолч.jpg не найден. Используется стандартное изображение.",
                                  "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {

                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки фото по умолчанию: {ex.Message}");
            }
        }


        //сохранение пути фото
        private void SavePhotoPath(string photoPath)
        {
            try
            {
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string appFolder = System.IO.Path.Combine(appDataPath, "WeddingAgency");
                System.IO.Directory.CreateDirectory(appFolder);

                string configFile = System.IO.Path.Combine(appFolder, "photo_path.txt");
                System.IO.File.WriteAllText(configFile, photoPath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения пути: {ex.Message}");
            }
        }

        //загрузка фото
        private void LoadPhoto()
        {
            try
            {
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string configFile = System.IO.Path.Combine(appDataPath, "WeddingAgency", "photo_path.txt");

                if (System.IO.File.Exists(configFile))
                {
                    string savedPath = System.IO.File.ReadAllText(configFile);
                    if (System.IO.File.Exists(savedPath))
                    {
                        LoadAndDisplayImage(savedPath);
                        return;
                    }
                }

                LoadDefaultPhoto();
            }
            catch (Exception ex)
            {
                LoadDefaultPhoto();
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки фото: {ex.Message}");
            }
        }
    }
}