using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace laba12
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void SelectFileButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                SelectedFileTextBlock.Text = $"Вибрано: {openFileDialog.FileName}";
            }
        }

        
        private void FileListBox_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effects = DragDropEffects.Copy;
            else
                e.Effects = DragDropEffects.None;
        }

        
        private void FileListBox_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effects = DragDropEffects.Copy;
            else
                e.Effects = DragDropEffects.None;
        }

       
        private void FileListBox_Drop(object sender, DragEventArgs e)
        {
            string[] droppedItems = (string[])e.Data.GetData(DataFormats.FileDrop);

            foreach (string path in droppedItems)
            {
                if (Directory.Exists(path))
                {
                    
                    FileListBox.Items.Add($"📁 {path}");
                    foreach (string file in Directory.GetFiles(path))
                    {
                        FileListBox.Items.Add($"    📄 {file}");
                    }
                }
                else if (File.Exists(path))
                {
                    
                    FileListBox.Items.Add($"📄 {path}");
                }
            }
        }
    }
}