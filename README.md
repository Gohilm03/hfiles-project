# HFiles — Mini Medical Record Dashboard (Monorepo)

## What is included
- `backend/` - ASP.NET Core Web API (C#) that provides Signup/Login/Profile/File upload/list/delete. Uses MySQL.
- `frontend/` - Next.js (App Router + Tailwind) frontend with Signup, Login, Dashboard.

## Quick start
1. Install requirements:
   - .NET 8 SDK
   - MySQL
   - Node.js (LTS)
2. Run DB script:
   - `mysql -u root -p < db-init.sql`
3. Backend:
   - Edit `backend/appsettings.json` and set your MySQL password.
   - Open `backend` in Visual Studio (or VS Code) and run the project.
   - Note API base URL printed in console (e.g., https://localhost:7130). If different from `http://localhost:5000`, update frontend fetch URLs.
4. Frontend:
   - `cd frontend`
   - `npm install`
   - `npm run dev` (http://localhost:3000)

## How to push to GitHub
1. From repo root:
   ```
   git init
   git add .
   git commit -m "Initial commit - HFiles monorepo"
   gh repo create hfiles-project --public --source=. --remote=origin
   git push -u origin main
   ```
   (If you don't have `gh`, create the repo on GitHub and add remote `git remote add origin <URL>`.)

## Notes & improvements
- This project uses simple GUID tokens for login — replace with JWT or cookie sessions for production.
- File validation: backend allows pdf/png/jpg/jpeg. Add size limits as needed.
- You can convert the backend to EF Core for easier migrations.