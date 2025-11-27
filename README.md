# Radzen Demo - MDI-Style Blazor Server Application

A modern .NET 9 Blazor Server application demonstrating a legacy MDI (Multiple Document Interface) style system using Radzen UI components. This project showcases multiple independent floating windows that can be opened, moved, resized, and closed without interfering with each other.

## 🎯 Features

### Core Functionality
- **Multiple Independent Windows**: Open multiple module windows simultaneously
- **Draggable Windows**: Click and drag windows by their title bar
- **Resizable Windows**: Resize windows from any edge or corner
- **Window Management**: Each window maintains its own state and z-index
- **LocalStorage Persistence**: Window positions and sizes are saved and restored
- **Active Window Highlighting**: Visual feedback showing which window is currently active
- **Sidebar Navigation**: Fixed left sidebar with menu items for opening modules

### Student Management Modules

#### 1. Student Profile
- Comprehensive student information form
- Fields: Name, ID, Grade Level, School, Email, Date of Birth, Parent Contact
- Save and Reset functionality
- Radzen form components with validation-ready structure

#### 2. Student Behavior
- Data grid showing behavior incidents
- Columns: Date, Incident Description, Severity, Reported By, Action Taken
- Color-coded severity badges (Minor, Moderate, Major)
- Add new record functionality
- Sortable and paginated grid

#### 3. Student Schedule
- Weekly class schedule display
- Columns: Day, Time, Subject, Teacher, Room
- Complete Monday-Friday schedule with multiple periods
- Refresh functionality
- Sortable data grid

#### 4. Student Fees
- Fee management with payment tracking
- Summary cards showing Total Outstanding, Total Paid, and Total Amount
- Columns: Term, Fee Type, Amount, Due Date, Status
- Individual and bulk payment functionality
- Status badges (Paid, Outstanding, Pending)

#### 5. Student Attendance
- Comprehensive attendance tracking
- Summary statistics (Total Days, Present, Absent, Late, Attendance Rate)
- Filter by attendance status
- Columns: Date, Day, Status, Time In, Remarks
- Color-coded status badges
- 30-day attendance history with realistic dummy data

## 🏗️ Project Structure

```
RadzendDemo/
├── Components/
│   ├── App.razor                 # Main app component with Radzen CSS/JS
│   ├── _Imports.razor            # Global using directives
│   ├── BaseModule.razor          # Shared layout for all modules
│   ├── WindowContainer.razor     # Individual floating window component
│   ├── WindowManager.razor       # Manages all open windows
│   └── Layout/                   # Default Blazor layout files
├── Modules/
│   ├── _Imports.razor            # Module-specific imports
│   ├── StudentProfile.razor      # Student profile form module
│   ├── StudentBehavior.razor     # Behavior incidents module
│   ├── StudentSchedule.razor     # Class schedule module
│   ├── StudentFees.razor         # Fee management module
│   └── StudentAttendance.razor   # Attendance tracking module
├── Pages/
│   ├── _Imports.razor            # Page-specific imports
│   └── Index.razor               # Main page with sidebar and workspace
├── wwwroot/
│   ├── css/
│   │   └── site.css              # Custom MDI styles
│   └── js/
│       └── windowManager.js      # LocalStorage and z-index management
├── Program.cs                    # Application configuration
└── README.md                     # This file
```

## 🔧 Technology Stack

- **.NET 9.0** - Latest .NET framework
- **Blazor Server** - Server-side Blazor with SignalR
- **Radzen.Blazor 8.1.4** - Comprehensive UI component library
- **JavaScript Interop** - For localStorage and DOM manipulation
- **C# 12** - Latest C# language features

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed
- A modern web browser (Chrome, Edge, Firefox, Safari)
- (Optional) Visual Studio 2022 or VS Code with C# extension

### Running the Application

1. **Clone or navigate to the project directory**
   ```bash
   cd radzendemo
   ```

2. **Restore dependencies** (if needed)
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Open your browser** and navigate to:
   - HTTPS: `https://localhost:5001`
   - HTTP: `http://localhost:5000`

The application will launch with a sidebar on the left showing the Student Management System menu.

## 📖 Usage Guide

### Opening Windows
1. Click any menu item in the left sidebar (e.g., "Student Profile", "Student Behavior")
2. A new floating window will appear in the workspace area
3. If the window is already open, it will be brought to the front

### Moving Windows
1. Click and hold the window's title bar (colored header)
2. Drag the window to your desired position
3. Release to drop the window
4. Position is automatically saved to localStorage

### Resizing Windows
1. Hover over any edge or corner of a window
2. The cursor will change to indicate resize direction
3. Click and drag to resize
4. Minimum size constraints prevent windows from becoming too small
5. Size is automatically saved to localStorage

### Closing Windows
1. Click the "×" button in the top-right corner of any window
2. The window will close and its localStorage state will be cleared

### Window Management
- **Active Window**: Click anywhere inside a window to bring it to front
- **Multiple Windows**: Open as many windows as needed simultaneously
- **Z-Index Management**: Windows automatically layer based on click order
- **Persistence**: Window positions and sizes persist across page refreshes

## 🎨 Styling & Customization

### Color Scheme
- **Primary Gradient**: Purple to violet gradient (#667eea to #764ba2)
- **Background**: Light gray (#f5f5f5)
- **Window Shadow**: Subtle shadow with active window glow effect
- **Badges**: Color-coded for different statuses (Success, Warning, Danger, Info)

### Customization Points
All styles are located in `wwwroot/css/site.css`:
- `.mdi-container` - Main layout container
- `.sidebar` - Left navigation panel
- `.floating-window` - Individual window styling
- `.window-header` - Draggable title bar
- `.resize-handle` - Resize interaction areas
- `.module-container` - Module content layout

## 🔌 JavaScript Interop

The `windowManager.js` file provides:
- **saveWindowState**: Persists window position/size to localStorage
- **loadWindowState**: Restores window state from localStorage
- **clearWindowState**: Removes window state from localStorage
- **getMaxZIndex**: Calculates highest z-index for layering
- **bringToFront**: Updates z-index to bring window forward

## 📦 Key Components Explained

### WindowContainer.razor
- Handles individual window rendering
- Implements drag and resize functionality
- Manages localStorage persistence
- Provides click-to-front interaction

### WindowManager.razor
- Tracks all open windows
- Opens new windows dynamically
- Prevents duplicate windows
- Manages window lifecycle

### BaseModule.razor
- Provides consistent layout for all modules
- Includes title bar, action buttons area, and content body
- Ensures uniform appearance across modules

### Module Components
Each module (Profile, Behavior, Schedule, Fees, Attendance) includes:
- Dummy data for demonstration
- Radzen UI components (grids, forms, buttons)
- Action buttons (Save, Add, Filter, etc.)
- Responsive design

## 🛠️ Development Notes

### Adding New Modules

1. **Create Module Component** in `Modules/` folder:
   ```razor
   @* YourModule.razor *@
   <BaseModule ModuleTitle="Your Module" ActionButtons="@actionButtons">
       @* Your content here *@
   </BaseModule>
   
   @code {
       // Your logic here
   }
   ```

2. **Update WindowManager.razor** to include your module:
   ```csharp
   "YourModule" => builder => builder.OpenComponent<RadzendDemo.Modules.YourModule>(0),
   ```

3. **Add Menu Item** in `Pages/Index.razor`:
   ```razor
   <RadzenPanelMenuItem Text="Your Module" 
                        Icon="your_icon" 
                        Click="@(() => OpenModule("YourModule"))" />
   ```

### Database Integration (Future)
Currently uses dummy in-memory data. To add database:
1. Install Entity Framework Core
2. Create DbContext and models
3. Replace dummy data with database queries
4. Add dependency injection for data services

## 📝 License

This is a demonstration project created for educational purposes.

## 🤝 Contributing

This is a demo project. Feel free to fork and customize for your own needs.

## 📧 Support

For issues or questions about:
- **Radzen Components**: [Radzen Documentation](https://www.radzen.com/documentation/)
- **.NET Blazor**: [Microsoft Blazor Documentation](https://docs.microsoft.com/aspnet/core/blazor/)

## 🎉 Acknowledgments

- **Radzen.Blazor** - For the excellent UI component library
- **Microsoft** - For .NET and Blazor framework
- **Legacy MDI Systems** - For the inspiration behind this interface design

---

**Built with ❤️ using .NET 9 Blazor Server and Radzen UI Components**

