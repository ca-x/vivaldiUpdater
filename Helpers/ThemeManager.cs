using System;
using System.Windows;
using System.Windows.Media;

namespace VivaldiUpdater.Helpers
{
    public static class ThemeManager
    {
        public const string PinkTheme = "pink";
        public const string NintendoTheme = "nintendo";

        public static void ApplyTheme(ResourceDictionary resources, string theme)
        {
            if (resources == null)
            {
                return;
            }

            if (string.Equals(theme, NintendoTheme, StringComparison.OrdinalIgnoreCase))
            {
                ApplyNintendoTheme(resources);
            }
            else
            {
                ApplyPinkTheme(resources);
            }
        }

        public static string NormalizeTheme(string theme)
        {
            return string.Equals(theme, NintendoTheme, StringComparison.OrdinalIgnoreCase) ? NintendoTheme : PinkTheme;
        }

        private static void ApplyPinkTheme(ResourceDictionary resources)
        {
            SetBrush(resources, "TextPrimaryBrush", "#3B2530");
            SetBrush(resources, "TextMutedBrush", "#8C5870");
            SetBrush(resources, "TextSubtleBrush", "#A5798B");
            SetBrush(resources, "AccentBrush", "#E14E77");
            SetBrush(resources, "AccentHoverBrush", "#CC3D66");
            SetBrush(resources, "AccentPressedBrush", "#A82F55");
            SetBrush(resources, "AccentSoftBrush", "#FBD9E4");
            SetBrush(resources, "SuccessBrush", "#1F8A5D");
            SetBrush(resources, "InfoBrush", "#5560C2");
            SetBrush(resources, "WarningBrush", "#D2691E");
            SetBrush(resources, "ErrorBrush", "#D0455B");
            SetBrush(resources, "SurfaceBrush", "#FCFFFFFF");
            SetBrush(resources, "SurfaceSecondaryBrush", "#FBE3EC");
            SetBrush(resources, "SurfaceBorderBrush", "#EFC7D7");
            SetBrush(resources, "TrackOffBrush", "#F0D8E2");
            SetBrush(resources, "TrackOnBrush", "#E14E77");
            SetBrush(resources, "TitleForegroundBrush", "#FFFFFF");
            SetBrush(resources, "TitleHoverBrush", "#2EFFFFFF");
            SetBrush(resources, "TitlePressedBrush", "#52FFFFFF");

            SetGradient(resources, "AppWindowBackgroundBrush", "#FFFDF0F5", "#FFF8DBE9", "#FFF3C8DC");
            SetGradient(resources, "AccentGradientBrush", "#FFFF85A9", "#FFEE4F7A", "#FFC33462");
            SetGradient(resources, "AccentGradientHoverBrush", "#FFF47B9E", "#FFE1466F", "#FFB02C57");
        }

        private static void ApplyNintendoTheme(ResourceDictionary resources)
        {
            SetBrush(resources, "TextPrimaryBrush", "#2A2024");
            SetBrush(resources, "TextMutedBrush", "#7C5450");
            SetBrush(resources, "TextSubtleBrush", "#9A716D");
            SetBrush(resources, "AccentBrush", "#E60012");
            SetBrush(resources, "AccentHoverBrush", "#CE000F");
            SetBrush(resources, "AccentPressedBrush", "#A3000B");
            SetBrush(resources, "AccentSoftBrush", "#FBD8D9");
            SetBrush(resources, "SuccessBrush", "#008C45");
            SetBrush(resources, "InfoBrush", "#007AA8");
            SetBrush(resources, "WarningBrush", "#C65300");
            SetBrush(resources, "ErrorBrush", "#B3261E");
            SetBrush(resources, "SurfaceBrush", "#FCFFFFFF");
            SetBrush(resources, "SurfaceSecondaryBrush", "#FAE9E7");
            SetBrush(resources, "SurfaceBorderBrush", "#EFC6C2");
            SetBrush(resources, "TrackOffBrush", "#F1D9D6");
            SetBrush(resources, "TrackOnBrush", "#E60012");
            SetBrush(resources, "TitleForegroundBrush", "#FFFFFF");
            SetBrush(resources, "TitleHoverBrush", "#2EFFFFFF");
            SetBrush(resources, "TitlePressedBrush", "#52FFFFFF");

            SetGradient(resources, "AppWindowBackgroundBrush", "#FFFFF7F4", "#FFFDE7E3", "#FFFAD2CB");
            SetGradient(resources, "AccentGradientBrush", "#FFFF5C4D", "#FFE92619", "#FFB30D04");
            SetGradient(resources, "AccentGradientHoverBrush", "#FFE6463A", "#FFD71C10", "#FF9A0900");
        }

        private static void SetBrush(ResourceDictionary resources, string key, string color)
        {
            var dictionary = FindResourceDictionary(resources, key) ?? resources;
            dictionary[key] = new SolidColorBrush(ToColor(color));
        }

        private static void SetGradient(ResourceDictionary resources, string key, string start, string middle, string end)
        {
            var dictionary = FindResourceDictionary(resources, key) ?? resources;
            dictionary[key] = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1),
                GradientStops = new GradientStopCollection
                {
                    new GradientStop(ToColor(start), 0),
                    new GradientStop(ToColor(middle), 0.58),
                    new GradientStop(ToColor(end), 1)
                }
            };
        }

        private static ResourceDictionary FindResourceDictionary(ResourceDictionary resources, string key)
        {
            if (resources.Contains(key))
            {
                return resources;
            }

            foreach (ResourceDictionary dictionary in resources.MergedDictionaries)
            {
                var match = FindResourceDictionary(dictionary, key);
                if (match != null)
                {
                    return match;
                }
            }

            return null;
        }

        private static Color ToColor(string color)
        {
            return (Color)ColorConverter.ConvertFromString(color);
        }
    }
}
