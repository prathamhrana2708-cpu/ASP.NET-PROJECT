Act as a senior ASP.NET Core developer and build a complete, working mini website named:

“Job Portal Management and Application Tracking System”

Build it using ASP.NET Core MVC (.NET 8), C#, Entity Framework Core, SQL Server, ASP.NET Core Identity, Bootstrap 5, HTML, CSS, and basic JavaScript.

## Project Purpose

Create a small, professional job portal website where:
- Job seekers can register, log in, view available jobs, apply for jobs, and track their application status.
- Admin can log in, manage job postings, view applications, and update application status.

This is a college mini project, so keep the design simple, clean, responsive, and easy to demonstrate in a viva.

## User Roles

Create exactly two roles using ASP.NET Core Identity:

1. JobSeeker
2. Admin

Seed one default Admin account:
- Email: admin@jobportal.com
- Password: Admin@123

Job seekers can register themselves through the website.

## Core Workflow

Job Seeker:
Register/Login → View Jobs → Open Job Details → Apply for Job → View My Applications → Check Application Status

Admin:
Login → Manage Jobs → Add/Edit/Delete/Activate/Close Jobs → View Applications → Update Application Status

## Required Pages

Build only these 6–7 main pages:

1. Home Page
   - Show a welcome section.
   - Display the latest 6 active jobs as Bootstrap cards.
   - Show buttons for “Browse Jobs” and “Register”.

2. Register / Login Pages
   - Use ASP.NET Core Identity for registration and login.
   - New users must be assigned the “JobSeeker” role automatically.
   - Show proper validation and error messages.

3. Job Listing Page
   - Display all active jobs in Bootstrap cards or a responsive table.
   - Include a simple search box to search jobs by Title or Location.
   - Show job title, company name, location, posted date, and last date to apply.
   - Add a “View Details” button for each job.

4. Job Details and Apply Page
   - Display complete job details: title, company, location, description, required skills, posted date, and last date to apply.
   - If the user is not logged in, show a message and redirect them to login before applying.
   - If logged in as JobSeeker, show an application form with:
     - Full Name
     - Email
     - Phone Number
     - Resume Upload (PDF/DOC/DOCX only)
   - Prevent duplicate applications for the same job by the same user.
   - Show success message after successful application.

5. My Applications Page
   - Accessible only to logged-in JobSeekers.
   - Show all jobs the user has applied for.
   - Display job title, company, applied date, and current application status.
   - Use color badges for statuses:
     - Pending: warning
     - Under Review: info
     - Shortlisted: primary
     - Rejected: danger
     - Selected: success

6. Admin Job Management Page
   - Accessible only to Admin.
   - Show all jobs in a table.
   - Allow Admin to:
     - Add a new job
     - Edit an existing job
     - Delete a job
     - Activate or close a job
   - Show confirmation before deleting a job.
   - Show success/error messages after every action.

7. Admin Application Management Page
   - Accessible only to Admin.
   - Show all job applications in a table.
   - Display applicant name, email, phone, applied job, resume link, applied date, and status.
   - Allow Admin to change application status using a dropdown:
     Pending, Under Review, Shortlisted, Rejected, Selected.
   - Save the updated status and show a success message.

## Database Design

Use Entity Framework Core Code-First approach with SQL Server.

Create these entities:

1. ApplicationUser : IdentityUser
   - Add FullName property.
   - Store user role through ASP.NET Core Identity roles.

2. Job
   - JobId (int, primary key)
   - Title (string, required)
   - CompanyName (string, required)
   - Location (string, required)
   - Description (string, required)
   - RequiredSkills (string, required)
   - PostedDate (DateTime)
   - LastDateToApply (DateTime, required)
   - IsActive (bool, default true)
   - Navigation property: List<JobApplication> Applications

3. JobApplication
   - ApplicationId (int, primary key)
   - JobId (int, foreign key to Job)
   - UserId (string, foreign key to ApplicationUser)
   - FullName (string, required)
   - Email (string, required)
   - Phone (string, required)
   - ResumeFilePath (string)
   - AppliedDate (DateTime)
   - Status (string, default “Pending”)
   - Navigation properties: Job and ApplicationUser

Create the required one-to-many relationships:
- One Job can have many JobApplications.
- One ApplicationUser can have many JobApplications.
- One user can apply only once for one specific job.

## Important Rules

- Only logged-in users with the JobSeeker role can apply for jobs.
- Only users with the Admin role can access Admin pages.
- Use [Authorize(Roles = "Admin")] for admin controllers/actions.
- Use [Authorize(Roles = "JobSeeker")] for job application and My Applications pages.
- Use Data Annotations for all required fields and validation.
- Use Entity Framework Core migrations to create the SQL Server database.
- Use dependency injection for repositories or DbContext services.
- Use Bootstrap 5 for responsive layout, cards, tables, forms, buttons, and alerts.
- Show success and error messages using TempData and Bootstrap alerts.
- Add anti-forgery protection for all forms.
- Upload resume files to wwwroot/Resumes folder.
- Validate resume file type as PDF, DOC, or DOCX.
- Keep all code clean, well-organized, and understandable for a college student.

## Folder Structure

Create a proper ASP.NET Core MVC structure:

- Controllers
  - HomeController
  - JobsController
  - ApplicationsController
  - AdminController
- Models
  - ApplicationUser.cs
  - Job.cs
  - JobApplication.cs
  - JobViewModels
- Data
  - ApplicationDbContext.cs
  - DbSeeder.cs
- Views
  - Home/Index.cshtml
  - Jobs/Index.cshtml
  - Jobs/Details.cshtml
  - Jobs/Apply.cshtml
  - Applications/MyApplications.cshtml
  - Admin/ManageJobs.cshtml
  - Admin/ManageApplications.cshtml
- wwwroot
  - css
  - js
  - Resumes

## Do Not Include

Do not include:
- Online payment
- Video interviews
- Real-time chat
- AI resume analysis
- Multiple company/employer accounts
- Complex analytics dashboard
- Email or SMS notifications
- Advanced resume builder
- External job API integration
- Multi-language support
- Complex reporting

## Expected Output

Provide:
1. Complete project structure.
2. All models with relationships and validation attributes.
3. ApplicationDbContext and EF Core configuration.
4. Identity setup with roles and default admin seeding.
5. All controllers with proper authorization.
6. All Razor views using Bootstrap 5.
7. Migration commands to create the database.
8. Instructions to run the project.
9. A short explanation of how to demonstrate the project in a college viva.

The final website must be complete, executable, professional-looking, simple to understand, and suitable for an ASP.NET Core MVC college mini project.