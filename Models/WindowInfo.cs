using Microsoft.AspNetCore.Components;

namespace RadzendDemo.Models
{
    /// <summary>
    /// Represents information about an open window in the MDI workspace.
    /// Used by WindowManager and Taskbar for tracking window state.
    /// </summary>
    public class WindowInfo
    {
        /// <summary>
        /// Unique identifier for the window
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Display title of the window (e.g., "Student Profile")
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Component name for icon mapping (e.g., "StudentProfile")
        /// </summary>
        public string ComponentName { get; set; } = string.Empty;

        /// <summary>
        /// The Blazor content to render inside the window
        /// </summary>
        public RenderFragment? Content { get; set; }

        /// <summary>
        /// Whether this window is currently minimized to the taskbar
        /// </summary>
        public bool IsMinimized { get; set; } = false;

        /// <summary>
        /// Whether this window is currently the active/focused window
        /// </summary>
        public bool IsActive { get; set; } = false;

        /// <summary>
        /// Z-index for window layering
        /// </summary>
        public int ZIndex { get; set; } = 1000;

        /// <summary>
        /// Window position and size for restoration
        /// </summary>
        public double Left { get; set; } = 100;
        public double Top { get; set; } = 100;
        public double Width { get; set; } = 600;
        public double Height { get; set; } = 400;

        /// <summary>
        /// Whether the window is maximized
        /// </summary>
        public bool IsMaximized { get; set; } = false;

        /// <summary>
        /// Whether the window should automatically resize to fit its content
        /// </summary>
        public bool AutoSize { get; set; } = true;

        /// <summary>
        /// Whether the user has manually resized this window (disables auto-sizing)
        /// </summary>
        public bool ManualResize { get; set; } = false;

        /// <summary>
        /// Module type for determining default sizing behavior
        /// </summary>
        public string ModuleType { get; set; } = string.Empty;

        /// <summary>
        /// Gets the icon name for this window based on component name
        /// </summary>
        public string GetIconName()
        {
            return ComponentName switch
            {
                "StudentProfile" => "account_circle",
                "StudentBehavior" => "psychology",
                "StudentSchedule" => "schedule",
                "StudentFees" => "payments",
                "StudentAttendance" => "event_available",
                _ => "window"
            };
        }

        /// <summary>
        /// Gets the default size for this window based on module type
        /// </summary>
        public (double width, double height) GetDefaultSize()
        {
            return ComponentName switch
            {
                "StudentProfile" => (500, 400),      // Compact form
                "StudentFees" => (600, 450),         // Medium form
                "StudentSchedule" => (800, 500),     // Grid with 5-8 rows
                "StudentBehavior" => (900, 600),     // Large data grid
                "StudentAttendance" => (900, 600),   // Large data grid
                _ => (600, 400)                      // Default size
            };
        }

        /// <summary>
        /// Gets the module type category for sizing behavior
        /// </summary>
        public string GetModuleType()
        {
            return ComponentName switch
            {
                "StudentProfile" => "form",
                "StudentFees" => "form",
                "StudentSchedule" => "grid",
                "StudentBehavior" => "grid",
                "StudentAttendance" => "grid",
                _ => "default"
            };
        }
    }
}