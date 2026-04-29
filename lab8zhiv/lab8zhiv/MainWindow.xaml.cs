using Microsoft.Win32;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace lab8zhiv
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            cmbFontFamily.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);
            cmbFontFamily.SelectedItem = new FontFamily("Segoe UI");
            cmbFontSize.Text = "14";
            cmbLanguage.SelectedIndex = 0;
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "RTF files (*.rtf)|*.rtf|Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (dlg.ShowDialog() == true)
            {
                TextRange range = new TextRange(rtbEditor.Document.ContentStart, rtbEditor.Document.ContentEnd);

                using (FileStream fs = new FileStream(dlg.FileName, FileMode.Open))
                {
                    if (Path.GetExtension(dlg.FileName).ToLower() == ".rtf")
                        range.Load(fs, DataFormats.Rtf);
                    else
                        range.Load(fs, DataFormats.Text);
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "RTF files (*.rtf)|*.rtf|Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (dlg.ShowDialog() == true)
            {
                TextRange range = new TextRange(rtbEditor.Document.ContentStart, rtbEditor.Document.ContentEnd);

                using (FileStream fs = new FileStream(dlg.FileName, FileMode.Create))
                {
                    if (Path.GetExtension(dlg.FileName).ToLower() == ".rtf")
                        range.Save(fs, DataFormats.Rtf);
                    else
                        range.Save(fs, DataFormats.Text);
                }
            }
        }

        private void cmbFontFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFontFamily != null && cmbFontFamily.SelectedItem != null && rtbEditor != null)
            {
                rtbEditor.Selection.ApplyPropertyValue(
                    TextElement.FontFamilyProperty,
                    cmbFontFamily.SelectedItem);
            }
        }

        private void cmbFontSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFontSize != null && rtbEditor != null && !string.IsNullOrWhiteSpace(cmbFontSize.Text))
            {
                rtbEditor.Selection.ApplyPropertyValue(
                    TextElement.FontSizeProperty,
                    cmbFontSize.Text);
            }
        }

        private void AlignLeft_Click(object sender, RoutedEventArgs e)
        {
            rtbEditor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Left);
        }

        private void AlignCenter_Click(object sender, RoutedEventArgs e)
        {
            rtbEditor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Center);
        }

        private void AlignRight_Click(object sender, RoutedEventArgs e)
        {
            rtbEditor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Right);
        }

        private void cmbLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (btnOpen == null) return;

            if (cmbLanguage.SelectedIndex == 0)
            {
                Title = "Текстовий редактор";
                btnOpen.Content = "Відкрити";
                btnSave.Content = "Зберегти";
                btnLeft.Content = "Ліворуч";
                btnCenter.Content = "Центр";
                btnRight.Content = "Праворуч";
            }
            else
            {
                Title = "Text Editor";
                btnOpen.Content = "Open";
                btnSave.Content = "Save";
                btnLeft.Content = "Left";
                btnCenter.Content = "Center";
                btnRight.Content = "Right";
            }
        }

        private void rtbEditor_SelectionChanged(object sender, RoutedEventArgs e)
        {
            object fontFamily = rtbEditor.Selection.GetPropertyValue(TextElement.FontFamilyProperty);
            if (fontFamily != DependencyProperty.UnsetValue)
                cmbFontFamily.SelectedItem = fontFamily;

            object fontSize = rtbEditor.Selection.GetPropertyValue(TextElement.FontSizeProperty);
            if (fontSize != DependencyProperty.UnsetValue)
                cmbFontSize.Text = fontSize.ToString();
        }
    }
}