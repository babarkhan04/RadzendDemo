# How to Run the Application

## 🚀 Quick Start (Simplest Method)

Open a terminal/command prompt in the project folder and run:

```bash
dotnet run
```

Then open your browser to: **https://localhost:5001**

That's it! 🎉

---

## 📋 Step-by-Step Instructions

### Step 1: Verify Prerequisites

Make sure you have .NET 9 installed:
```bash
dotnet --version
```

You should see `9.0.xxx`. If not, download from: https://dotnet.microsoft.com/download/dotnet/9.0

### Step 2: Navigate to Project

```bash
cd C:\Users\cw\Desktop\radzendemo
```

### Step 3: Restore Packages (First Time Only)

```bash
dotnet restore
```

### Step 4: Build the Project

```bash
dotnet build
```

You should see: `Build succeeded. 0 Warning(s) 0 Error(s)`

### Step 5: Run the Application

```bash
dotnet run
```

Wait for the output:
```
Now listening on: https://localhost:5001
Now listening on: http://localhost:5000
Application started. Press Ctrl+C to shut down.
```

### Step 6: Open in Browser

Open your web browser and navigate to:
- **HTTPS** (recommended): https://localhost:5001
- **HTTP**: http://localhost:5000

If you see a certificate warning (browser doesn't trust the dev certificate):
- Click "Advanced" → "Proceed anyway" (it's safe for local development)

### Step 7: Use the Application

You should see:
- **Left side**: Purple sidebar with "Student System" header
- **Right side**: Gray workspace area with welcome message

Click any menu item like **"Student Profile"** to open a floating window!

---

## 🎯 What You Should See

### On First Load
```
┌─────────────────┬──────────────────────────────────────┐
│                 │                                      │
│  Student System │    Student Management System        │
│                 │                                      │
│  ▼ Student Info │    [Window icon]                    │
│    • Profile    │    Select a menu item from the      │
│    • Behavior   │    sidebar to open a window         │
│    • Schedule   │                                      │
│    • Fees       │    Multiple windows can be opened   │
│    • Attendance │    simultaneously                    │
│                 │                                      │
│  Academic       │                                      │
│  Reports        │                                      │
│  Settings       │                                      │
└─────────────────┴──────────────────────────────────────┘
```

### After Clicking "Student Profile"
A floating window will appear with:
- Purple gradient header with "Student Profile" title
- Form fields (Name, ID, Grade, etc.)
- Save and Reset buttons at the top

---

## 🔧 Troubleshooting

### Problem: Port 5001 already in use

**Solution 1**: Use different port
```bash
dotnet run --urls "https://localhost:6001;http://localhost:6000"
```

**Solution 2**: Stop the conflicting application
```bash
# Windows
netstat -ano | findstr :5001
taskkill /PID <PID_NUMBER> /F

# Mac/Linux
lsof -i :5001
kill -9 <PID>
```

### Problem: Build errors

**Solution**: Clean and rebuild
```bash
dotnet clean
dotnet restore
dotnet build
```

### Problem: Browser shows "Connection refused"

Make sure the application is running:
- You should see "Now listening on..." in the terminal
- Don't close the terminal window while using the app
- Press Ctrl+C to stop the server

### Problem: White screen or errors in browser

1. Open browser console (F12)
2. Check for JavaScript errors
3. Try hard refresh: Ctrl+Shift+R (Windows) or Cmd+Shift+R (Mac)

### Problem: CSS not loading properly

Clear browser cache:
- Chrome: Ctrl+Shift+Delete → Clear browsing data
- Or use Incognito/Private mode

---

## 🎮 Testing the Application

### Test 1: Open a Window
1. Click **"Student Profile"** in the sidebar
2. A window should appear in the center
3. ✅ Window has purple header
4. ✅ Form fields are populated with dummy data

### Test 2: Drag a Window
1. Click and hold the purple title bar
2. Move your mouse
3. ✅ Window follows your cursor
4. Release to drop

### Test 3: Resize a Window
1. Hover over the edge or corner of a window
2. Cursor should change (↔️ ↕️ ⤡)
3. Click and drag
4. ✅ Window resizes

### Test 4: Open Multiple Windows
1. Click **"Student Behavior"**
2. Click **"Student Fees"**
3. Click **"Student Schedule"**
4. ✅ All windows are open simultaneously
5. ✅ You can switch between them

### Test 5: Z-Index (Bring to Front)
1. With multiple windows open
2. Click on a window in the background
3. ✅ That window comes to the front
4. ✅ Active window has blue glowing border

### Test 6: Close a Window
1. Click the **×** button in any window's title bar
2. ✅ Window closes
3. ✅ Other windows remain open

### Test 7: Persistence
1. Move and resize windows
2. Refresh the browser page (F5)
3. Open the same windows again
4. ✅ Windows appear in the same positions

### Test 8: Module Functions

**Student Profile**:
- Change "Full Name" field
- Click "Save" → Check console for log
- Click "Reset" → Form returns to defaults

**Student Behavior**:
- Click "Add Record" → New row appears at top
- Click column headers → Data sorts

**Student Fees**:
- Look at summary totals at top
- Click "Pay" on an outstanding fee
- ✅ Status changes to "Paid"
- ✅ Totals update automatically

**Student Attendance**:
- Use filter dropdown
- Select "Absent"
- ✅ Grid shows only absent records
- Click "Clear Filter" → All records return

---

## 🎨 Customization Quick Tips

### Change Sidebar Color
Edit `wwwroot/css/site.css`:
```css
.sidebar-header {
    background: linear-gradient(135deg, #YOUR_COLOR_1, #YOUR_COLOR_2);
}
```

### Change Window Header Color
Edit `wwwroot/css/site.css`:
```css
.window-header {
    background: linear-gradient(135deg, #YOUR_COLOR_1, #YOUR_COLOR_2);
}
```

### Change Background Color
Edit `wwwroot/css/site.css`:
```css
.desktop-workspace {
    background: #YOUR_COLOR;
}
```

---

## 🛑 Stopping the Application

In the terminal where `dotnet run` is running:
- Press **Ctrl+C**
- You'll see: "Application is shutting down..."

---

## 📞 Need Help?

1. Check **README.md** for detailed documentation
2. Check **PROJECT_SUMMARY.md** for technical details
3. Check **QUICKSTART.md** for usage guide

---

## ✅ Success Checklist

- [ ] .NET 9 SDK installed
- [ ] Terminal opened in project folder
- [ ] `dotnet run` executed successfully
- [ ] Browser opened to https://localhost:5001
- [ ] Sidebar visible on left
- [ ] Workspace area visible on right
- [ ] Clicked a menu item
- [ ] Window appeared and is functional
- [ ] Can drag, resize, and close windows

If all boxes are checked: **🎉 SUCCESS!**

---

**Application is now running and ready to use!**

