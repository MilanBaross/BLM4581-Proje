using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace KampusPortali.Models
{
    public enum OgunTuru
    {
        [Display(Name = "Öğle")]
        Ogle,

        [Display(Name = "Akşam")]
        Aksam
    }

    public static class OgunTuruUzantilari
    {
        public static string GorunenAd(this OgunTuru ogun) =>
            typeof(OgunTuru).GetMember(ogun.ToString())[0]
                .GetCustomAttribute<DisplayAttribute>()?.Name ?? ogun.ToString();
    }
}
