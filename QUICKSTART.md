# Quick Start Guide

## Running the Application

1. **Start the application**:
   ```bash
   dotnet run
   ```

2. **Open your browser** to:
   - https://localhost:5001 (recommended)
   - http://localhost:5000

## Using the Application

### Opening a Window
1. Look at the **left sidebar** with the purple header "Student System"
2. Expand **"Student Information"** menu item (should be expanded by default)
3. Click any of these options:
   - **Student Profile** - Opens a form with student details
   - **Student Behavior** - Opens a grid with behavior incidents
   - **Student Schedule** - Opens a weekly class schedule
   - **Student Fees** - Opens fee management with payment tracking
   - **Student Attendance** - Opens attendance records with filtering

### Interacting with Windows
- **Move**: Click and drag the purple title bar
- **Resize**: Drag any edge or corner of the window
- **Close**: Click the × button in the top-right
- **Focus**: Click anywhere inside a window to bring it to front

### Window Features
- ✅ Multiple windows can be open at the same time
- ✅ Each window remembers its position and size
- ✅ Windows won't reload when you open/close others
- ✅ Active window has a glowing blue border
- ✅ All changes persist across page refreshes

## Testing Each Module

### 1. Student Profile
- Edit student information
- Change dropdown values
- Click "Save" to log changes
- Click "Reset" to restore defaults

### 2. Student Behavior
- View paginated behavior records
- Sort by clicking column headers
- Click "Add Record" to add a new incident
- Notice color-coded severity badges

### 3. Student Schedule
- View complete weekly schedule
- Sort by day, time, or subject
- Click "Refresh" to reload data

### 4. Student Fees
- View fee summary at the top
- See payment status with badges
- Click "Pay" on individual outstanding fees
- Click "Pay All Outstanding" to pay all at once
- Watch totals update in real-time

### 5. Student Attendance
- View 30 days of attendance history
- See summary statistics (attendance rate, etc.)
- Use the filter dropdown to show specific statuses
- Click "Clear Filter" to show all records
- Notice color-coded attendance status

## Keyboard Shortcuts
None currently implemented, but you can add them in future versions!

## Tips & Tricks

1. **Open Multiple Windows**: Try opening all 5 modules at once to see the MDI interface in action
2. **Arrange Your Workspace**: Drag windows to create your preferred layout
3. **Persistent Layout**: Refresh the page - your window positions will be restored!
4. **Focus Management**: Click between windows to see the active border effect
5. **Data Interaction**: Try the interactive features (buttons, filters, sorting) in each module

## Troubleshooting

### Window won't move
- Make sure you're clicking and dragging from the **purple title bar** area
- The window content area is for scrolling, not dragging

### Window disappeared
- It might be positioned off-screen
- Close it using the sidebar menu (clicking the same item might bring it back)
- Or clear localStorage in browser dev tools

### Application won't start
```bash
# Clean and rebuild
dotnet clean
dotnet build
dotnet run
```

### Port already in use
Edit `Properties/launchSettings.json` to change the port numbers

## Next Steps

- **Customize Modules**: Edit files in `Modules/` folder
- **Add New Modules**: Follow the guide in README.md
- **Style Changes**: Edit `wwwroot/css/site.css`
- **Data Integration**: Replace dummy data with real database calls

---

**Enjoy your MDI Blazor experience! 🚀**

