using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using System.IO;

namespace lab_22
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {

            InitializeComponent();
            foreach (FontFamily font in Fonts.SystemFontFamilies)
            {
                cbFonts.Items.Add(font.Source);
            }
        }
        private void btnBold_Click(object sender, RoutedEventArgs e)
        {
            EditingCommands.ToggleBold.Execute(null, editor);
        }

        private void btnItalic_Click(object sender, RoutedEventArgs e)
        {
            EditingCommands.ToggleItalic.Execute(null, editor);
        }

        private void btnUnderline_Click(object sender, RoutedEventArgs e)
        {
            EditingCommands.ToggleUnderline.Execute(null, editor);
        }
        private void cbFonts_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cbFonts.SelectedItem != null)
            {
                editor.Selection.ApplyPropertyValue(
                    System.Windows.Documents.TextElement.FontFamilyProperty,
                    new FontFamily(cbFonts.SelectedItem.ToString()));
            }
        }
        private void cbSize_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cbSize.SelectedItem != null)
            {
                string size = ((System.Windows.Controls.ComboBoxItem)cbSize.SelectedItem).Content.ToString();

                editor.Selection.ApplyPropertyValue(
                    System.Windows.Documents.TextElement.FontSizeProperty,
                    Convert.ToDouble(size));
            }
        }
        private void btnLeft_Click(object sender, RoutedEventArgs e)
        {
            editor.Selection.ApplyPropertyValue(
                System.Windows.Documents.Paragraph.TextAlignmentProperty,
                TextAlignment.Left);
        }

        private void btnCenter_Click(object sender, RoutedEventArgs e)
        {
            editor.Selection.ApplyPropertyValue(
                System.Windows.Documents.Paragraph.TextAlignmentProperty,
                TextAlignment.Center);
        }

        private void btnRight_Click(object sender, RoutedEventArgs e)
        {
            editor.Selection.ApplyPropertyValue(
                System.Windows.Documents.Paragraph.TextAlignmentProperty,
                TextAlignment.Right);
        }
        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();

            if (dlg.ShowDialog() == true)
            {
                TextRange textRange = new TextRange(
                    editor.Document.ContentStart,
                    editor.Document.ContentEnd);

                using (FileStream fs = new FileStream(dlg.FileName, FileMode.Open))
                {
                    textRange.Load(fs, DataFormats.Rtf);
                }
            }
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();

            if (dlg.ShowDialog() == true)
            {
                TextRange textRange = new TextRange(
                    editor.Document.ContentStart,
                    editor.Document.ContentEnd);

                using (FileStream fs = new FileStream(dlg.FileName, FileMode.Create))
                {
                    textRange.Save(fs, DataFormats.Rtf);
                }
            }
        }
        private void btnUA_Click(object sender, RoutedEventArgs e)
        {
            btnOpen.Content = "Відкрити";
            btnSave.Content = "Зберегти";
            btnBold.Content = "Ж";
            btnItalic.Content = "К";
            btnUnderline.Content = "П";
            btnLeft.Content = "←";
            btnCenter.Content = "↔";
            btnRight.Content = "→";
            this.Title = "Текстовий редактор";
        }

        private void btnEN_Click(object sender, RoutedEventArgs e)
        {
            btnOpen.Content = "Open";
            btnSave.Content = "Save";
            btnBold.Content = "B";
            btnItalic.Content = "I";
            btnUnderline.Content = "U";
            btnLeft.Content = "Left";
            btnCenter.Content = "Center";
            btnRight.Content = "Right";
            this.Title = "Text Editor";
        }
    }
 }

