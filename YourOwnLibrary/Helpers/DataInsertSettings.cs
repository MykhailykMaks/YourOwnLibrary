using System.Linq;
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
                textBox.PreviewTextInput -= PreviewTextInput;
                textBox.PreviewKeyDown -= PreviewKeyDown;
                DataObject.RemovePastingHandler(textBox, Pasting);

                if (!string.IsNullOrEmpty((string)e.NewValue))
                {
                    textBox.PreviewTextInput += PreviewTextInput;
                    textBox.PreviewKeyDown += PreviewKeyDown;
                    DataObject.AddPastingHandler(textBox, Pasting);
                }
            }
            else if (d is PasswordBox passwordBox)
            {
                passwordBox.PreviewTextInput -= PreviewTextInput;
                passwordBox.PreviewKeyDown -= PreviewKeyDown;
                DataObject.RemovePastingHandler(passwordBox, Pasting);

                if (!string.IsNullOrEmpty((string)e.NewValue))
                {
                    passwordBox.PreviewTextInput += PreviewTextInput;
                    passwordBox.PreviewKeyDown += PreviewKeyDown;
                    DataObject.AddPastingHandler(passwordBox, Pasting);
                }
            }
        }

        private static void PreviewKeyDown(object sender, KeyEventArgs e)
        {
            DependencyObject d = sender as DependencyObject;
            string inputType = GetInputType(d);

            int caretIndex = -1;
            if (sender is TextBox tb) caretIndex = tb.CaretIndex;

            if (e.Key == Key.Space)
            {
                if (inputType == "MixedNoSpace" || inputType == "Email" ||
                    inputType == "AlphaNumeric" || inputType == "PasswordLimited")
                {
                    e.Handled = true;
                    return;
                }

                if (caretIndex == 0)
                {
                    e.Handled = true;
                }
            }
        }

        private static void PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            DependencyObject d = sender as DependencyObject;
            string inputType = GetInputType(d);

            if (sender is TextBox tb && tb.CaretIndex == 0 && e.Text == " ")
            {
                e.Handled = true;
                return;
            }

            if (inputType == "Email" && sender is TextBox textBox)
            {
                if (new Regex("[^a-zA-Z0-9@._-]+").IsMatch(e.Text))
                {
                    e.Handled = true; return;
                }
                string futureText = textBox.Text.Insert(textBox.CaretIndex, e.Text);
                if (futureText.Count(c => c == '@') > 1 || futureText.Count(c => c == '.') > 1)
                {
                    e.Handled = true; return;
                }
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

                case "AlphaNumeric":
                    e.Handled = new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ0-9]+").IsMatch(e.Text);
                    break;

                case "PasswordLimited":
                    e.Handled = new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ0-9@_*]+").IsMatch(e.Text);
                    break;

                case "BookTitle":
                    e.Handled = new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ0-9\\s.,:;\'\"&!?()\\-]+").IsMatch(e.Text);
                    break;

                case "AuthorName":
                    e.Handled = new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ\'\\s.\\-]+").IsMatch(e.Text);
                    break;
            }
        }

        private static void Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                DependencyObject d = sender as DependencyObject;
                string inputType = GetInputType(d);

                if (sender is TextBox tb && tb.CaretIndex == 0 && text.StartsWith(" "))
                {
                    e.CancelCommand(); return;
                }

                if ((inputType == "MixedNoSpace" || inputType == "Email" ||
                     inputType == "AlphaNumeric" || inputType == "PasswordLimited") && text.Contains(" "))
                {
                    e.CancelCommand(); return;
                }

                if (inputType == "Numbers" && new Regex("[^0-9]+").IsMatch(text))
                    e.CancelCommand();
                else if (inputType == "Text" && new Regex("[^a-zA-Zа-яА-Я\\s]+").IsMatch(text))
                    e.CancelCommand();
                else if (inputType == "Mixed" && new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ'0-9\\s]+").IsMatch(text))
                    e.CancelCommand();
                else if (inputType == "MixedNoSpace" && new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ'0-9]+").IsMatch(text))
                    e.CancelCommand();
                else if (inputType == "AlphaNumeric" && new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ0-9]+").IsMatch(text))
                    e.CancelCommand();
                else if (inputType == "PasswordLimited" && new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ0-9@_*]+").IsMatch(text))
                    e.CancelCommand();
                else if (inputType == "BookTitle" && new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ0-9\\s.,:;\'\"&!?()\\-]+").IsMatch(text))
                    e.CancelCommand();
                else if (inputType == "AuthorName" && new Regex("[^a-zA-Zа-яА-ЯіІїЇєЄґҐ\'\\s.\\-]+").IsMatch(text))
                    e.CancelCommand();

                else if (inputType == "Email" && sender is TextBox textBox)
                {
                    if (new Regex("[^a-zA-Z0-9@._-]+").IsMatch(text))
                    {
                        e.CancelCommand(); return;
                    }
                    string currentText = textBox.Text;
                    if (textBox.SelectionLength > 0)
                        currentText = currentText.Remove(textBox.SelectionStart, textBox.SelectionLength);

                    string futureText = currentText.Insert(textBox.CaretIndex, text);
                    if (futureText.Count(c => c == '@') > 1 || futureText.Count(c => c == '.') > 1)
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