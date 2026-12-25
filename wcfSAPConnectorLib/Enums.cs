// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Enumerators.cs" company="Arthrex">
//   2015
// Arthrex SAP Connector Service Host
// </copyright>
// <summary>
//   Defines the Enumerators and helper methods
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace wcfSAPConnectorLib
{
    public static class Enums
    {

        /// <summary>
        /// SAP Destination
        /// </summary>
        public enum DestinationConfig_Code 
        {
            [Description("Sandbox")]
            SND = 1,
            [Description("Development")]
            DEV = 2,
            [Description("Staging")]
            STG = 3,
            [Description("Production")]
            PRD = 4
        }

        /// <summary>
        /// Goods Movement BAPI codes
        /// </summary>
        public enum GM_Transaction_Code
        {
            [Description("Goods receipt for purchase order")]
            MB01 = 1,
            [Description("Goods receipt for production order")]
            MB31 = 2,
            [Description("Goods issue")]
            MB1A = 3,
            [Description("Transfer posting")]
            MB1B = 4,
            [Description("Other goods receipt")]
            MMB1C = 5,
            [Description("Reversal of goods movements")]
            MB11 = 6,
            [Description("Subsequent adjustment with regard to a subcontract order")]
            MB04 = 7
          }

        /// <summary>
        /// GetDescriptionFromEnumValue
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetDescriptionFromEnumValue(Enum value)
        {
            DescriptionAttribute attribute = value.GetType()
                .GetField(value.ToString())
                .GetCustomAttributes(typeof(DescriptionAttribute), false)
                .SingleOrDefault() as DescriptionAttribute;
            return attribute == null ? value.ToString() : attribute.Description;
        }

        /// <summary>
        /// GetEnumValueFromDescription
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="description"></param>
        /// <returns></returns>
        public static T GetEnumValueFromDescription<T>(string description)
        {
            var type = typeof(T);
            if (!type.IsEnum)
                throw new ArgumentException();
            FieldInfo[] fields = type.GetFields();
            var field = fields.SelectMany(f => f.GetCustomAttributes(typeof(DescriptionAttribute), false), 
                                         (f, a) => new { Field = f, Att = a }).SingleOrDefault(a => ((DescriptionAttribute)a.Att)
                                         .Description == description);

            return field == null ? default(T) : (T)field.Field.GetRawConstantValue();
        }


    }
}
