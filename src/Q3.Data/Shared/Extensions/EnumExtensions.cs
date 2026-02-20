using System.ComponentModel;

namespace WC.Data.Shared.Extensions
{
    public static class Enum
    {
        public static string GetDescription<T>(this T enumValue)
        {
            var fieldInfo = enumValue?.GetType()?.GetField(enumValue.ToString() ?? "");

            if (fieldInfo != null)
            {
                var descriptionAttributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (descriptionAttributes != null && descriptionAttributes.Length > 0)
                {
                    return descriptionAttributes[0].Description;
                }
            }

            return string.Empty;
        }

        public static string GetCategory<T>(this T enumValue)
        {
            var fieldInfo = enumValue?.GetType()?.GetField(enumValue.ToString() ?? "");

            if (fieldInfo != null)
            {
                var categoryAttributes = (CategoryAttribute[])fieldInfo.GetCustomAttributes(typeof(CategoryAttribute), false);

                if (categoryAttributes != null && categoryAttributes.Length > 0)
                {
                    return categoryAttributes[0].Category;
                }
            }

            return string.Empty;
        }
    }
}
