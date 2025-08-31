using Microsoft.AspNetCore.Mvc;

namespace Application.MainModule.Common.Models.TradingView
{
    /// <summary>
    /// ApiExplorerSettings for TradingView controller
    /// </summary>
    public class TvApiExplorerSettingsAttribute : ApiExplorerSettingsAttribute
    {
        /// <summary>
        /// Internal global variable, because of attribute
        /// </summary>
        internal static bool DisplayEndpoints { get; set; } = false;

        public TvApiExplorerSettingsAttribute()
        {
            IgnoreApi = !DisplayEndpoints;
        }
    }
}
