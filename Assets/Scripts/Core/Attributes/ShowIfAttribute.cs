using System;
using UnityEngine;

namespace TNova.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ShowIfAttribute : PropertyAttribute
    {
        public readonly string fieldName;
        public readonly object[] compareValues;

        /// <param name="fieldName">Name of the field to compare</param>
        /// <param name="compareValues">Values that enable this field</param>
        public ShowIfAttribute(
            string fieldName,
            params object[] compareValues)
        {
            this.fieldName = fieldName;
            this.compareValues = compareValues;
        }
    }
}