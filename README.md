# Taskboard

A small team task tracker for Windows, built with WinForms on .NET 8.

Each person signs up with their company. Everyone in a company shares its projects and tasks. Owners and admins manage the team, the company settings and the plan.

## Run it

Needs Windows 10 or 11 and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```
dotnet run --project src/Taskboard
```

Data is stored in a local SQLite file at `%LOCALAPPDATA%\Taskboard\taskboard.db`. It is created and filled with demo data on the first run. Delete the file to start over.

## Demo logins

All demo users have the password `Password123!`.

| Company | Plan | Owner | Member |
|---|---|---|---|
| Acme Logistics | Team | alice@acme.test | bob@acme.test |
| Globex Studio | Free | carol@globex.test | dave@globex.test |

You can also create a new company from **Sign up** on the login screen.

## Screens

| Screen | What you can do |
|---|---|
| Sign in | Sign in, show password, forgot password, go to sign up. Five wrong passwords lock the account for two minutes. |
| Sign up | Create your user and your company, pick an industry and a plan. |
| Dashboard | Task counts, your open tasks, the company's recent activity, start a new project. |
| Projects | Search, show archived, create, open, edit, archive or restore projects. |
| Project | Filter tasks by status, add, edit, complete and delete tasks, see progress. |
| Task (dialog) | Title, details, assignee, priority, status and due date. |
| Team | See members and seats used, invite members, change roles, reset passwords, remove members. |
| Reports | Filter tasks by date, status and assignee, export to CSV. |
| Settings | Company name and industry, change plan (owner only). |
| Profile | Name, email, theme, notification preference, change password, sign out. |

## Project layout

```
src/Taskboard/
├── Program.cs          # entry point
├── AppNavigator.cs     # switches between top-level screens
├── Session.cs          # signed-in user and company
├── Controls/NavBar     # top navigation on every signed-in screen
├── Forms/              # one form per screen or dialog
└── Data/               # SQLite access, sign in / sign up, models
```

## Credits

The sign-in lockout and salted password idea come from [BavinnK/SecureLoginForm](https://github.com/BavinnK/SecureLoginForm) (MIT).

## License

MIT
