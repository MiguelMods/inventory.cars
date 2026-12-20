// @ClaudeCode: touch here - read [Display(Name)] from enum values for views
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace inventory.cars.site.Models
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
        }
    }
}
