# Job Portal Management and Application Tracking System

A full-stack ASP.NET Core MVC (.NET 8) web application designed for job seekers to explore job openings, apply with resumes, and track their application statuses in real time, while empowering administrators to manage job postings and candidate applications.

---

## 🚀 Key Features

### For Job Seekers
- **Registration & Authentication**: Self-registration with automatic assignment to the `JobSeeker` role.
- **Job Exploration**: Browse active job postings with real-time keyword and location search filtering.
- **Job Details & Application**: Complete job descriptions, required skill tags, application deadlines, and secure resume file upload (`.pdf`, `.doc`, `.docx` up to 5MB).
- **Duplicate Prevention**: Prevents duplicate applications for the same job posting by the same user.
- **Application Tracking**: Dedicated "My Applications" dashboard displaying applied date, organization, downloadable resume link, and real-time color-coded status badges:
  - `Pending` (Warning/Yellow)
  - `Under Review` (Info/Cyan)
  - `Shortlisted` (Primary/Blue)
  - `Rejected` (Danger/Red)
  - `Selected` (Success/Green)

### For Administrators
- **Secured Admin Area**: Protected by `[Authorize(Roles = "Admin")]`.
- **Job Management**:
  - Add new job postings with deadline validation.
  - Edit existing job details.
  - One-click Activate / Close status toggle.
  - Delete job postings with modal confirmation (cascades to associated applications).
- **Application Management**:
  - Filter applicants by specific job posting or application status.
  - View applicant contact information (Name, Email, Phone).
  - Download / View submitted candidate resumes.
  - Update candidate application status (`Pending`, `Under Review`, `Shortlisted`, `Rejected`, `Selected`) with instant feedback.

---

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core MVC (.NET 8.0)
- **Language**: C# 12
- **ORM**: Entity Framework Core 8 (Code-First)
- **Database**: Microsoft SQL Server (Local / SQLEXPRESS)
- **Authentication & Authorization**: ASP.NET Core Identity (Role-based access control)
- **Frontend**: Bootstrap 5.3, Bootstrap Icons, HTML5, CSS3, JavaScript
- **Security**: Anti-Forgery Tokens (`[ValidateAntiForgeryToken]`), Password Hashing, File Type & Size Validation

---

## 📂 Project Structure

```
JobPortal/
├── Controllers/
│   ├── AccountController.cs       # Registration, Login, Logout, AccessDenied
│   ├── AdminController.cs         # Job management & candidate application status updates
│   ├── ApplicationsController.cs  # Job seeker's "My Applications" tracking
│   ├── HomeController.cs          # Landing page with stats, hero, & latest 6 jobs
│   └── JobsController.cs          # Job search, details, & resume application upload
├── Data/
│   ├── ApplicationDbContext.cs    # EF Core DbContext with unique constraints & relations
│   ├── DbSeeder.cs                # Seeds Admin & JobSeeker roles, Admin user, & initial jobs
│   └── Migrations/                # EF Core Code-First migration files
├── Models/
│   ├── ApplicationUser.cs         # Extended IdentityUser with FullName property
│   ├── Job.cs                     # Job entity (Title, Company, Skills, Dates, IsActive)
│   ├── JobApplication.cs          # Application entity (FKs to Job & User, Status, Resume)
│   └── JobViewModels/
│       └── JobViewModels.cs       # ViewModels for Registration, Login, Apply, Admin, etc.
├── Views/
│   ├── Account/                   # Login, Register, AccessDenied views
│   ├── Admin/                     # ManageJobs, CreateJob, EditJob, ManageApplications views
│   ├── Applications/              # MyApplications tracking view
│   ├── Home/                      # Landing page Index & Privacy views
│   ├── Jobs/                      # Job listing, Details, & Apply views
│   └── Shared/                    # _Layout.cshtml (Bootstrap 5 navbar, alerts, footer)
├── wwwroot/
│   ├── css/site.css               # Custom theme, cards, badges, and responsive styles
│   ├── js/site.js                 # Client-side scripts
│   └── Resumes/                   # Destination folder for uploaded candidate resumes
├── appsettings.json               # Database connection strings & configurations
└── Program.cs                     # App entry point, DI, Identity, Cookie auth, Pipeline
```

---

## 🗄️ Database Design & Code-First Schema

### 1. `AspNetUsers` (`ApplicationUser : IdentityUser`)
- `Id` (string, PK)
- `FullName` (nvarchar(100), required)
- `Email`, `UserName`, `PasswordHash`, etc.

### 2. `Jobs` (`Job`)
- `JobId` (int, PK, Identity)
- `Title` (nvarchar(150), required)
- `CompanyName` (nvarchar(150), required)
- `Location` (nvarchar(100), required)
- `Description` (nvarchar(max), required)
- `RequiredSkills` (nvarchar(max), required)
- `PostedDate` (datetime2, default `DateTime.Now`)
- `LastDateToApply` (datetime2, required)
- `IsActive` (bit, default `true`)

### 3. `JobApplications` (`JobApplication`)
- `ApplicationId` (int, PK, Identity)
- `JobId` (int, FK to `Jobs`, `OnDelete: Cascade`)
- `UserId` (nvarchar(450), FK to `AspNetUsers`, `OnDelete: Restrict`)
- `FullName` (nvarchar(100), required)
- `Email` (nvarchar(max), required)
- `Phone` (nvarchar(max), required)
- `ResumeFilePath` (nvarchar(max), path to uploaded file)
- `AppliedDate` (datetime2, default `DateTime.Now`)
- `Status` (nvarchar(50), default `'Pending'`)

### Database Constraints:
- **Composite Unique Index**: `IX_JobApplications_JobId_UserId` ensures a user can apply only once for any given job.

---

## 🔑 Default Credentials

### Default Administrator Account (Auto-Seeded)
- **Email:** `admin@jobportal.com`
- **Password:** `Admin@123`
- **Role:** `Admin`

### Job Seeker Account
- Create your own account anytime via the **Register** link on the top navigation bar.
- Any registered user is automatically assigned the `JobSeeker` role.

---

## ⚙️ How to Run the Project

### Prerequisites
1. [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Microsoft SQL Server (SQL Server Express, Developer, or LocalDB)

### Step 1: Clone or Open the Project
Open a terminal in the project directory:
```bash
cd "c:\Users\Dipesh\OneDrive\Desktop\job"
```

### Step 2: Verify Connection String
In [appsettings.json](file:///c:/Users/Dipesh/OneDrive/Desktop/job/appsettings.json):
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=JobPortalDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```
*(If using LocalDB instead of SQLEXPRESS, change `Server=.\\SQLEXPRESS;` to `Server=(localdb)\\mssqllocaldb;`)*

### Step 3: Database Migrations
Migrations are already included in the project, and the database automatically migrates and seeds on app startup!

If you wish to apply migrations manually from the CLI:
```bash
dotnet ef database update
```

To create a new migration in the future:
```bash
dotnet ef migrations add <MigrationName>
```

### Step 4: Run the Application
```bash
dotnet run
```
Open your browser and navigate to:
**`http://localhost:5041`** or **`https://localhost:7285`**

---

## 🎓 College Viva & Demonstration Guide

### Demonstration Steps:
1. **Home Page**: Show the modern hero banner, portal statistics (Total Jobs, Companies, Applications), and the latest 6 active jobs cards.
2. **Job Seeker Workflow**:
   - Click **Register** → Create an account (e.g. `alex@example.com` / `Password@123`).
   - Notice the automatic login and welcome message.
   - Click **Browse Jobs** → Filter by skill (e.g. `.NET` or `SQL`) or location.
   - Click **View Details** on a job → Fill out the application form, upload a sample `.pdf` resume, and click **Submit Application**.
   - Show the redirect to **My Applications** displaying status badge **Pending** and the uploaded resume link.
   - Try to re-apply for the same job → Show that duplicate application is prevented.
3. **Admin Workflow**:
   - Log out and log in as Admin (`admin@jobportal.com` / `Admin@123`).
   - Navigate to **Admin Panel → Manage Jobs**:
     - Demonstrate editing a job or toggling its status between Active/Closed.
     - Demonstrate the Delete confirmation modal.
     - Click **Post New Job** to publish a new vacancy.
   - Navigate to **Admin Panel → Manage Applications**:
     - Locate the job application submitted earlier by the candidate.
     - Download/view the candidate's resume.
     - Use the status dropdown to update status from `Pending` to `Shortlisted` or `Selected`.
4. **Verification**:
   - Log back in as the Job Seeker → Show that the status badge on **My Applications** has updated to **Shortlisted** or **Selected** in real time!

### Key Viva Questions & Answers:
- **Q1: Why did you use Entity Framework Core Code-First?**
  *A:* Code-First enables us to define the database schema directly in C# classes (`Job`, `JobApplication`, `ApplicationUser`). Changes are version-controlled through EF Core migrations, making the project portable across different developer environments without manual SQL scripts.
- **Q2: How is security handled?**
  *A:* ASP.NET Core Identity securely hashes passwords using PBKDF2 with HMAC-SHA256. Role-based authorization (`[Authorize(Roles = "Admin")]` and `[Authorize(Roles = "JobSeeker")]`) protects controller actions. All forms include Anti-Forgery tokens (`@Html.AntiForgeryToken()`) to prevent CSRF attacks, and uploaded resumes are validated by extension (`.pdf`, `.doc`, `.docx`) and stored with unique GUID file names to prevent overwrite/execution attacks.
- **Q3: How is duplicate job application prevented?**
  *A:* At the database level, a composite unique index is created on `(JobId, UserId)`. At the application level, `JobsController` verifies `_context.JobApplications.AnyAsync(a => a.JobId == id && a.UserId == user.Id)` before rendering the form or inserting a record.
- **Q4: How does Dependency Injection work in this project?**
  *A:* In `Program.cs`, services like `ApplicationDbContext`, `UserManager<ApplicationUser>`, and `SignInManager<ApplicationUser>` are registered with the DI container and injected into controllers through constructor injection.

