## JobStorage ထဲမှာ ဘာတွေရှိလဲ?

Background Jobs
Scheduled Jobs
Recurring Jobs
Failed Jobs
Job History

## Read Jobs
var monitoringApi =
    JobStorage.Current.GetMonitoringApi();

var succeededJobs =
    monitoringApi.SucceededJobs(0, 10);


## RecurringJob
RecurringJob.AddOrUpdate(
    "daily-report",
    () => reportService.GenerateReport(),
    "0 9 * * *");

RecurringJob.AddOrUpdate(
    "daily-report",
    () => reportService.GenerateReport(),
    Cron.Daily);


                Hangfire
                    │
         ┌──────────┴──────────┐
         │                     │
     JobStorage          RecurringJob
   (Where stored?)     (When to run?)

    🏢 JobStorage = Warehouse

    📦 RecurringJob = Every day deliver package schedule

## JobStorage

JobStorage is Hangfire's persistence layer that stores jobs, states, schedules, and execution history in a backend such as SQL Server or Redis.

## RecurringJob

RecurringJob is a Hangfire feature used to schedule jobs that run repeatedly according to a CRON expression.


## IRecurringJobManager ဆိုတာဘာလဲ?
IRecurringJobManager က Hangfire မှာ Recurring Jobs (ထပ်ခါထပ်ခါ Run မယ့် Jobs) တွေကို Programmatically Manage လုပ်ဖို့ အသုံးပြုတဲ့ Interface ပါ။
ရိုးရိုးပြောရရင် RecurringJob static class ရဲ့ DI-friendly version ဖြစ်တယ်။

## Hangfire Interfaces Summary
Interface	                Purpose
IBackgroundJobClient	    One-time Jobs (Enqueue, Schedule)
IRecurringJobManager	    Recurring Jobs (AddOrUpdate, RemoveIfExists)
JobStorage	                Store Jobs
IHostedService	            .NET Background Service (not Hangfire)

IBackgroundJobClient → တစ်ကြိမ်တည်း Run မယ့် Job
IRecurringJobManager → Schedule နဲ့ ထပ်ခါထပ်ခါ Run မယ့် Job



## IBackgroundJobClient
User Click Order
      ↓
Enqueue Job
      ↓
Run Once
      ↓
Done

## IRecurringJobManager
Application Start
      ↓
AddOrUpdate Job
      ↓
Cron.Hourly
      ↓
Run Every Hour
      ↓
Repeat










