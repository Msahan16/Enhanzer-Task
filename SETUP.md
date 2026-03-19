# Quick Start Guide

Follow these steps to get the Enhanzer application running locally.

## Prerequisites Check

- [ ] MySQL Server installed and running
- [ ] Node.js v18+ installed
- [ ] .NET SDK 10.0+ installed
- [ ] Git installed

Verify with:
```bash
mysql --version
node --version
npm --version
dotnet --version
git --version
```

## Step 1: Database Setup (5 min)

### Option A: Using MySQL Workbench
1. Open MySQL Workbench
2. Create new database: `enhanzer_db`
3. Ensure database connection uses: `localhost:3306` with user `root`

### Option B: Using MySQL Command Line
```bash
mysql -u root -p
# Enter your password (or skip if no password set)

CREATE DATABASE IF NOT EXISTS enhanzer_db;
EXIT;
```

**Note**: If your MySQL root user has a password, update the connection string in `EnhanzerAPI/appsettings.json`:
```json
"DefaultConnection": "Server=localhost;Port=3306;Database=enhanzer_db;User=root;Password=YourPassword;"
```

## Step 2: Download and Extract Project

```bash
# Navigate to project directory
cd "c:\Users\moham\Downloads\Enhanzer Task"

# Verify git is initialized
git status
```

## Step 3: Start Backend (.NET Core API) - Terminal 1

```bash
# Navigate to backend
cd EnhanzerAPI

# Restore packages
dotnet restore

# (Optional) Create/Update database
dotnet ef database update

# Run the API
dotnet run

# Wait for message: "Application started. Press Ctrl+C to shut down."
# API will run on:
#   - HTTP:  http://localhost:5000
#   - HTTPS: https://localhost:5001
```

**Status**: Backend is running ✓

## Step 4: Start Frontend (Angular) - Terminal 2

```bash
# Open a new terminal/CMD window
# Navigate to project root
cd "c:\Users\moham\Downloads\Enhanzer Task"

# Navigate to frontend
cd EnhanzerUI

# Install dependencies (first time only)
npm install

# Start development server
ng serve

# Wait for message: "✔ Compiled successfully."
# Frontend will run on: http://localhost:4200
```

**Status**: Frontend is running ✓

## Step 5: Access the Application

1. Open browser: http://localhost:4200
2. You should see the login page
3. Use credentials:
   - **Email**: `info@enhanzer.com`
   - **Password**: `Welcome#3`
4. Click **LOGIN**
5. After successful login, you'll see the Purchase Bill page

## Step 6: Test Purchase Bill Feature

1. **Add Item**:
   - Item: Select from autocomplete (e.g., "Mango")
   - Batch: Select a location from dropdown
   - Standard Cost: 100
   - Standard Price: 150
   - Quantity: 5
   - Discount: 20
   - Click **Add**

2. **View Summary**:
   - Check "Item Summary" section on the right
   - See all items in the table below

3. **Calculate Verification**:
   - Total Cost = (100 × 5) - 20% = 400 ✓
   - Total Selling = 150 × 5 = 750 ✓

## Stopping the Application

- **Backend**: Press `Ctrl+C` in the .NET terminal
- **Frontend**: Press `Ctrl+C` in the Angular terminal

## Troubleshooting

### Issue: MySQL Connection Error
**Solution**: 
- Ensure MySQL is running
- Check password in `appsettings.json`
- Verify database name: `enhanzer_db`

### Issue: Port 5000 already in use
**Solution**: 
```bash
# Change in EnhanzerAPI/Properties/launchSettings.json
# or set environment variable:
set ASPNETCORE_URLS=http://localhost:5002
```

### Issue: Port 4200 already in use
**Solution**:
```bash
# Use different port:
ng serve --port 4300
```

### Issue: CORS Error in browser
**Solution**:
- Ensure backend is running on `http://localhost:5000`
- Check `Program.cs` CORS policy includes `http://localhost:4200`

### Issue: npm ERR! during `npm install`
**Solution**:
```bash
# Clear npm cache
npm cache clean --force

# Delete node_modules and package-lock.json
rm -r node_modules
rm package-lock.json

# Reinstall
npm install
```

## File Structure

```
Enhanzer Task/
├── EnhanzerAPI/
│   ├── Controllers/          # API endpoints
│   ├── Models/              # Database models
│   ├── Data/                # DbContext
│   ├── Program.cs           # App configuration
│   ├── appsettings.json     # Settings & connection string
│   └── *.csproj
│
├── EnhanzerUI/
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/  # Login & PurchaseBill components
│   │   │   ├── services/    # API services
│   │   │   ├── guards/      # Auth guard
│   │   │   └── app.routes.ts # Routing config
│   │   ├── index.html
│   │   └── styles.css
│   ├── package.json
│   ├── angular.json
│   └── tsconfig.json
│
├── README.md                 # Full documentation
├── SETUP.md                  # This file
└── .git/
```

## Key API Endpoints

| Method | Endpoint | Purpose |
|--------|----------|---------|
| POST | `/api/auth/login` | Authenticate user |
| GET | `/api/purchasebill/locations` | Get locations |
| POST | `/api/purchasebill/add` | Add bill item |
| GET | `/api/purchasebill/items` | Get all items |
| DELETE | `/api/purchasebill/reset` | Clear bill |

## Next Steps

After successful setup:

1. **Customize**: Modify components in `EnhanzerUI/src/app/components/`
2. **Styling**: Edit CSS files in components
3. **Features**: Add more endpoints in `EnhanzerAPI/Controllers/`
4. **Database**: Create migrations with `dotnet ef migrations add MigrationName`

## Need Help?

- Check backend logs in terminal for errors
- Open browser DevTools (F12) for frontend errors
- Review README.md for detailed documentation
- Check MySQL is running: `mysql -u root -p`

---

**Time to complete**: ~10 minutes
