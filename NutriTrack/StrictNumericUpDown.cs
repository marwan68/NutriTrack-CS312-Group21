using System;
using System.Globalization;
using System.Windows.Forms;

namespace NutriTrack
{
    /// <summary>
    /// Preserves invalid typed text rather than allowing NumericUpDown to
    /// silently clamp it when focus changes. Save handlers validate Text
    /// before reading Value. Valid inputs retain native spinner behaviour.
    /// </summary>
    public class StrictNumericUpDown : NumericUpDown
    {
        private bool HasInvalidEdit => UserEdit &&
            (!decimal.TryParse(Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal number)
                || number < Minimum || number > Maximum
                || decimal.Round(number, Math.Min(DecimalPlaces, 28)) != number);

        protected override void ValidateEditText()
        {
            if (HasInvalidEdit) return;
            base.ValidateEditText();
        }

        // NumericUpDown also calls UpdateEditText on focus loss. Both paths
        // must preserve invalid text until the user corrects it.
        protected override void UpdateEditText()
        {
            if (HasInvalidEdit) return;
            base.UpdateEditText();
        }

        // A spinner click must not silently convert an invalid typed entry.
        public override void UpButton()
        {
            if (!HasInvalidEdit) base.UpButton();
        }

        public override void DownButton()
        {
            if (!HasInvalidEdit) base.DownButton();
        }

        // Explicit preset selection is an intentional replacement of input.
        internal void SetPreset(decimal value)
        {
            UserEdit = false;
            Value = value;
            ChangingText = true;
            Text = value.ToString((ThousandsSeparator ? "N" : "F") + DecimalPlaces,
                CultureInfo.CurrentCulture);
            UserEdit = false;
        }
    }
}
