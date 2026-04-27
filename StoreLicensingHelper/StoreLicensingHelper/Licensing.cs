using System;
using System.Threading.Tasks;
using Windows.Services.Store;
using System.Runtime.InteropServices;

namespace StoreLicensingHelper
{
    public static class Licensing
    {
        private static StoreContext _ctx;

        [ComImport]
        [Guid("3E68D4BD-7135-4D10-8018-9FB6D9F33FA1")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public interface IInitializeWithWindow // Changed to public
        {
            void Initialize(IntPtr hwnd);
        }

        public static void Initialize(IntPtr windowHandle)
        {
            _ctx ??= StoreContext.GetDefault();

            // Safe cast using 'as' to prevent InvalidCastException
            var initializer = _ctx as object as IInitializeWithWindow;

            if (initializer != null)
            {
                initializer.Initialize(windowHandle);
            }
            else
            {
                // This will show in your Output window instead of crashing the app
                System.Diagnostics.Debug.WriteLine("StoreLicensingHelper: Could not cast StoreContext to IInitializeWithWindow.");
            }
        }

        public static async Task<bool> IsLicensedAsync()
        {
            try
            {
                if (_ctx == null) return false;
                StoreAppLicense license = await _ctx.GetAppLicenseAsync();
                return license != null && license.IsActive;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("IsLicensedAsync Error: " + ex.Message);
                return false;
            }
        }

        public static async Task<bool> IsTrialAsync()
        {
            try
            {
                if (_ctx == null) return false;
                StoreAppLicense license = await _ctx.GetAppLicenseAsync();
                return license != null && license.IsTrial;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("IsTrial Error: " + ex.Message);
                return false;
            }
        }

        public static async Task<string> GetExpirationDateAsync()
        {
            try
            {
                if (_ctx == null) return "No Context";
                StoreAppLicense license = await _ctx.GetAppLicenseAsync();
                if (license != null)
                {
                    return license.ExpirationDate.ToString("yyyy-MM-dd");
                }
                return "No License Found";
            }
            catch (Exception)
            {
                return "Error Retrieving Expiry";
            }
        }
    }
}