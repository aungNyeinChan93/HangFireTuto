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
