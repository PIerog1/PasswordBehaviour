using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System.Linq;

namespace PasswordBehaviour
{
    public class PasswordStrengthBehavior : Behavior<Entry>
    {
        public static readonly BindableProperty StrengthTextProperty =
            BindableProperty.Create(nameof(StrengthText), typeof(string),
                typeof(PasswordStrengthBehavior), string.Empty, BindingMode.TwoWay);

        public string StrengthText
        {
            get => (string)GetValue(StrengthTextProperty);
            set => SetValue(StrengthTextProperty, value);
        }

        public static readonly BindableProperty StrengthColorProperty =
            BindableProperty.Create(nameof(StrengthColor), typeof(Color),
                typeof(PasswordStrengthBehavior), Colors.Transparent, BindingMode.TwoWay);

        public Color StrengthColor
        {
            get => (Color)GetValue(StrengthColorProperty);
            set => SetValue(StrengthColorProperty, value);
        }

        public static readonly BindableProperty StrengthTargetProperty =
            BindableProperty.Create(nameof(StrengthTarget), typeof(Label),
                typeof(PasswordStrengthBehavior), default(Label));

        public Label StrengthTarget
        {
            get => (Label)GetValue(StrengthTargetProperty);
            set => SetValue(StrengthTargetProperty, value);
        }

        protected override void OnAttachedTo(Entry entry)
        {
            base.OnAttachedTo(entry);
            entry.TextChanged += OnEntryTextChanged;
        }

        protected override void OnDetachingFrom(Entry entry)
        {
            entry.TextChanged -= OnEntryTextChanged;
            base.OnDetachingFrom(entry);
        }

        private void OnEntryTextChanged(object sender, TextChangedEventArgs e)
        {
            string pass = e.NewTextValue ?? string.Empty;

            if (string.IsNullOrEmpty(pass))
            {
                StrengthText = string.Empty;
                StrengthColor = Colors.Transparent;

                if (StrengthTarget != null)
                {
                    StrengthTarget.Text = string.Empty;
                    StrengthTarget.TextColor = Colors.Transparent;
                }

                return;
            }

            bool digit = pass.Any(char.IsDigit);
            bool upper = pass.Any(char.IsUpper);

            if (pass.Length < 8)
            {
                StrengthText = "Słabe";
                StrengthColor = Colors.Red;
            }
            else if (digit && upper)
            {
                StrengthText = "Silne";
                StrengthColor = Colors.Green;
            }
            else if (digit)
            {
                StrengthText = "Średnie";
                StrengthColor = Colors.Orange;
            }
            else
            {
                StrengthText = "Słabe";
                StrengthColor = Colors.Red;
            }

            if (StrengthTarget != null)
            {
                StrengthTarget.Text = StrengthText;
                StrengthTarget.TextColor = StrengthColor;
            }
        }
    }
}
