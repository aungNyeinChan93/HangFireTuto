# HangFireTuto.api

Minimal .NET 10 API demonstrating Hangfire background jobs and recurring jobs.

## What this project shows

- Configure Hangfire with SQL Server storage
- Enqueue one-time background jobs (IBackgroundJobClient)
- Schedule delayed jobs
- Add and manage recurring jobs (IRecurringJobManager)
- Expose Hangfire dashboard

## Requirements

- .NET 10 SDK
- SQL Server instance for Hangfire storage (connection string in `HangFireTuto.api/appsettings.json`)

A sample SQL script for Hangfire tables is included: `HangFireTuto.api/SqlTable/HangFire.Job.sql` (path shown in IDE view).

## Configuration

1. Open `HangFireTuto.api/appsettings.json` and set the `ConnectionStrings:Hangfire` value to your SQL Server.

## Run

From repository root:

1. Change directory into the API project and run the app:

   `cd HangFireTuto.api`
   `dotnet run`

2. In development the OpenAPI UI is enabled (see console output for URL).
3. The Hangfire dashboard is enabled and available at `/hangfire` when the app is running.

## Available endpoints

Base route: `/api/jobs`

- `GET /api/jobs/test-one` — Enqueue an immediate job that writes to console.
- `GET /api/jobs/test-two` — Schedule a job to run after a short delay.
- `GET /api/jobs` — Return current recurring jobs from JobStorage.
- `POST /api/jobs/email-send?message=Hello` — Schedule an email send job.
- `GET /api/jobs/JobManager` — Programmatic example that triggers/creates a recurring email job.

## Key files

- `Program.cs` — App startup and Hangfire registration.
- `Extensions/HangFireExtension.cs` — Hangfire service registration (uses SQL Server storage by default).
- `Features/Jobs` — Controller and job service implementations.
- `Features/HangFire/HangFireManager.cs` — Simple manager for controlling the Hangfire server.
- `appsettings.json` — Contains the `Hangfire` connection string key.

## Notes

- Hangfire is configured in `HangFireExtension` to use `ConnectionStrings:Hangfire`.
- The project uses the default Hangfire dashboard path (`/hangfire`).

## Troubleshooting

- If jobs are not persisting, verify the connection string and that the Hangfire tables exist in the target database.
- Check console output for errors during startup.



# Hangfire Notes

## Overview

Hangfire is a background job processing library for .NET applications.

It allows you to:

* Run jobs in the background
* Schedule jobs for later
* Run recurring jobs
* Monitor jobs through a dashboard

---

# JobStorage

## What is JobStorage?

`JobStorage` is Hangfire's persistence layer that stores jobs, states, schedules, and execution history in a backend such as SQL Server or Redis.

Think of it as the database where Hangfire stores all job information.

### What is stored in JobStorage?

* Background Jobs
* Scheduled Jobs
* Recurring Jobs
* Failed Jobs
* Job History

### Read Jobs from JobStorage

```csharp
var monitoringApi =
    JobStorage.Current.GetMonitoringApi();

var succeededJobs =
    monitoringApi.SucceededJobs(0, 10);
```

### Analogy

🏢 JobStorage = Warehouse

The warehouse stores all job information.

---

# RecurringJob

## What is RecurringJob?

`RecurringJob` is a Hangfire feature used to schedule jobs that run repeatedly according to a CRON expression.

### Example

```csharp
RecurringJob.AddOrUpdate(
    "daily-report",
    () => reportService.GenerateReport(),
    "0 9 * * *");
```

or

```csharp
RecurringJob.AddOrUpdate(
    "daily-report",
    () => reportService.GenerateReport(),
    Cron.Daily);
```

### Analogy

📦 RecurringJob = Every day delivery schedule

The schedule tells Hangfire when to run the job.

---

# Relationship

```text
                Hangfire
                    │
         ┌──────────┴──────────┐
         │                     │
     JobStorage          RecurringJob
   (Where stored?)     (When to run?)
```

* JobStorage = Where jobs are stored
* RecurringJob = When jobs should run

---

# IRecurringJobManager

## What is IRecurringJobManager?

`IRecurringJobManager` is used to programmatically manage recurring jobs.

It is the Dependency Injection (DI) friendly version of the static `RecurringJob` class.

### Example

```csharp
public class JobService
{
    private readonly IRecurringJobManager _jobManager;

    public JobService(
        IRecurringJobManager jobManager)
    {
        _jobManager = jobManager;
    }
}
```

### Add or Update Recurring Job

```csharp
_jobManager.AddOrUpdate(
    "daily-report",
    Job.FromExpression<IReportService>(
        x => x.GenerateReport()),
    Cron.Daily);
```

### Remove Job

```csharp
_jobManager.RemoveIfExists(
    "daily-report");
```

### Trigger Immediately

```csharp
_jobManager.Trigger(
    "daily-report");
```

---

# IBackgroundJobClient

## What is IBackgroundJobClient?

`IBackgroundJobClient` is used to create one-time background jobs.

### Immediate Job

```csharp
_backgroundJobClient.Enqueue(
    () => emailService.SendEmail());
```

### Delayed Job

```csharp
_backgroundJobClient.Schedule(
    () => emailService.SendEmail(),
    TimeSpan.FromMinutes(5));
```

---

# Hangfire Interfaces Summary

| Interface            | Purpose                                      |
| -------------------- | -------------------------------------------- |
| IBackgroundJobClient | One-time Jobs (Enqueue, Schedule)            |
| IRecurringJobManager | Recurring Jobs (AddOrUpdate, RemoveIfExists) |
| JobStorage           | Store Jobs                                   |
| IHostedService       | .NET Background Service (Not Hangfire)       |

---

# IBackgroundJobClient Flow

```text
User Click Order
      ↓
Enqueue Job
      ↓
Run Once
      ↓
Done
```

### Use Cases

* Send Email
* Send SMS
* Generate PDF
* Process Upload

---

# IRecurringJobManager Flow

```text
Application Start
      ↓
AddOrUpdate Job
      ↓
Cron.Hourly
      ↓
Run Every Hour
      ↓
Repeat
```

### Use Cases

* Database Cleanup
* Daily Reports
* Cache Refresh
* Log Cleanup
* Data Synchronization

---

# IBackgroundJobClient vs IRecurringJobManager

| Feature   | IBackgroundJobClient | IRecurringJobManager |
| --------- | -------------------- | -------------------- |
| Purpose   | Create Job           | Schedule Job         |
| Run Count | Once                 | Repeatedly           |
| Methods   | Enqueue, Schedule    | AddOrUpdate          |
| Use Case  | Email, SMS, PDF      | Cleanup, Reports     |
| Trigger   | User Action          | Cron Schedule        |

---

# Quick Summary

## JobStorage

Stores all Hangfire jobs and execution history.

```text
Warehouse
```

---

## RecurringJob

Schedules jobs to run repeatedly.

```text
Schedule
```

---

## IBackgroundJobClient

Creates one-time jobs.

```csharp
_backgroundJobClient.Enqueue(...)
```

Example:

* Send Email After Order
* Generate PDF

---

## IRecurringJobManager

Creates recurring jobs.

```csharp
_recurringJobManager.AddOrUpdate(...)
```

Example:

* Hourly Cleanup
* Daily Report

---

#

### JobStorage

> Hangfire persistence layer used to store jobs, states, schedules, and execution history.

### RecurringJob

> Hangfire feature used to schedule jobs repeatedly using CRON expressions.

### IBackgroundJobClient

> Used to create one-time background jobs.

### IRecurringJobManager

> Used to create and manage recurring background jobs.

---

# Memory Trick

🏢 JobStorage = Warehouse

📦 RecurringJob = Schedule

🚀 IBackgroundJobClient = Run Once

🔄 IRecurringJobManager = Run Repeatedly
