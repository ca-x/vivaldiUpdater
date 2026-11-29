using System;
using System.Collections.Generic;
using System.Linq;

namespace VivaldiUpdater.Model
{
    /// <summary>
    /// Command line switches that let the updater run without user interaction,
    /// which makes it usable in scripts and scheduled tasks.
    /// --auto-update : install pending updates right after the startup check
    /// --auto-exit   : close the app once the update run finishes
    /// </summary>
    public sealed class LaunchOptions
    {
        public bool AutoUpdate { get; private set; }

        public bool AutoExit { get; private set; }

        public static LaunchOptions Parse(IEnumerable<string> args)
        {
            var options = new LaunchOptions();
            if (args == null)
            {
                return options;
            }

            foreach (var raw in args.Skip(1))
            {
                var normalized = raw?.Trim();
                if (string.IsNullOrEmpty(normalized))
                {
                    continue;
                }

                // Accept -, -- and / prefixes; matching is case-insensitive
                normalized = normalized.TrimStart('-', '/').ToLowerInvariant();
                if (normalized == "auto-update" || normalized == "update")
                {
                    options.AutoUpdate = true;
                }
                else if (normalized == "auto-exit" || normalized == "quit-after-update")
                {
                    options.AutoExit = true;
                }
            }

            return options;
        }
    }
}
