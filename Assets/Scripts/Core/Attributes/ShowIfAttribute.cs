using System;
using UnityEngine;

namespace TNova.Core.Inspector
{
    /// <summary>
    /// Shows or disables a field in the Inspector
    /// depending on the value of an enum field.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class ShowIfAttribute : PropertyAttribute
    {
        // Name of the enum field to check (use nameof for safety)
        public readonly string enumFieldName;

        // Enum values that allow this field to be shown
        public readonly int[] enumValues;

        // If true, the field is disabled instead of hidden
        public readonly bool disableInsteadOfHide;

        /// <param name="enumFieldName">Name of the enum field</param>
        /// <param name="disableInsteadOfHide">
        /// If true → field is visible but disabled
        /// If false → field is completely hidden
        /// </param>
        /// <param name="enumValues">Enum values that enable the field</param>
        public ShowIfAttribute(string enumFieldName, bool disableInsteadOfHide, params object[] enumValues)
        {
            this.enumFieldName = enumFieldName;
            this.disableInsteadOfHide = disableInsteadOfHide;

            // Convert enum objects to int once (cheap & safe)
            this.enumValues = new int[enumValues.Length];
            for (int i = 0; i < enumValues.Length; i++)
            {
                this.enumValues[i] = (int)enumValues[i];
            }
        }

        // Convenience constructor (default = hide)
        public ShowIfAttribute(string enumFieldName, params object[] enumValues) : this(enumFieldName, false, enumValues) { }
    }
}