using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace YourOwnLibrary
{
    public class DataInsertSettings
    {
        public static readonly DependencyProperty InputTypeProperty =
            DependencyProperty.RegisterAttached(
                "InputType",
                typeof(string),
                typeof(DataInsertSettings),
                new PropertyMetadata(string.Empty, OnInputTypeChanged));

        public static string GetInputType(DependencyObject obj)
        {
            return (string)obj.GetValue(InputTypeProperty);
        }

        public static void SetInputType(DependencyObject obj, string value)
        {
            obj.SetValue(InputTypeProperty, value);
        }

        private static void OnInputTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                textBox.PreviewTextInput -= TextBox_PreviewTextInput;
                textBox.PreviewKeyDown -= TextBox_PreviewKeyDown;
                DataObject.RemovePastingHandler(textBox, TextBox_Pasting);

                if (!string.IsNullOrEmpty((string)e.NewValue))
                {
                    textBox.PreviewTextInput += TextBox_PreviewTextInput;
                    textBox.PreviewKeyDown += TextBox_PreviewKeyDown;
                    DataObject.AddPastingHandler(textBox, TextBox_Pasting);
                }
            }
        }

        private static void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            string inputType = GetInputType(textBox);

            if (e.Key == Key.Space)
            {
                if (inputType == "MixedNoSpace" || inputType == "Email")
                {
                    e.Handled = true;
                    return;
                }

                if (textBox.CaretIndex == 0)
                {
                    e.Handled = true;
                }
            }
        }

        private static void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            string inputType = GetInputType(textBox);

            if (textBox.CaretIndex == 0 && e.Text == " ")
            {
                e.Handled = true;
                return;
            }

            switch (inputType)
            {
                case "Numbers":
                    e.Handled = new Regex("[^0-9]+").IsMatch(e.Text);
                    break;

                case "Text":
                    e.Handled = new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ'\\s]+").IsMatch(e.Text);
                    break;

                case "Mixed":
                    e.Handled = new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ'0-9\\s]+").IsMatch(e.Text);
                    break;

                case "MixedNoSpace":
                    e.Handled = new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ'0-9]+").IsMatch(e.Text);
                    break;

                case "Email":
                    e.Handled = new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ'0-9@.]+").IsMatch(e.Text);
                    break;
            }
        }

        private static void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                TextBox textBox = sender as TextBox;
                string inputType = GetInputType(textBox);

                if (textBox.CaretIndex == 0 && text.StartsWith(" "))
                {
                    e.CancelCommand();
                    return;
                }

                if ((inputType == "MixedNoSpace" || inputType == "Email") && text.Contains(" "))
                {
                    e.CancelCommand();
                    return;
                }

                if (inputType == "Numbers" && new Regex("[^0-9]+").IsMatch(text))
                {
                    e.CancelCommand();
                }
                else if (inputType == "Text" && new Regex("[^a-zA-Zа-яА-Я\\s]+").IsMatch(text))
                {
                    e.CancelCommand();
                }
                else if (inputType == "Mixed" && new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ'0-9\\s]+").IsMatch(text))
                {
                    e.CancelCommand();
                }
                else if (inputType == "MixedNoSpace" && new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ'0-9]+").IsMatch(text))
                {
                    e.CancelCommand();
                }
                else if (inputType == "Email" && new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ'0-9@.]+").IsMatch(text))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }
    }
}