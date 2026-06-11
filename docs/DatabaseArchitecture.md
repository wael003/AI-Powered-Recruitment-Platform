# AI-Powered Recruitment Platform Database Architecture

## Overview

This document describes the database architecture for the AI-Powered Recruitment Platform.

---

# Entity Relationship Diagram (High Level)

```text
Roles
  |
  | 1:N
  |
Users ------------------- Companies
  |                           |
  |                           |
  |                       1:N |
  |                           |
  |                           v
  |                         Jobs
  |                           |
  |                           |
  |                       1:N |
  |                           |
  |                           v
  +------ Applications -------+
              |
              |
              v
         Interviews

Users
  |
  | M:N
  |
Skills
```

---

# Roles

Stores available system roles.

| Column | Type         | Constraints |
| ------ | ------------ | ----------- |
| Id     | int          | PK          |
| Name   | nvarchar(50) | Unique      |

### Sample Records

| Id | Name      |
| -- | --------- |
| 1  | Admin     |
| 2  | Recruiter |
| 3  | Candidate |

---

# Users

Stores all system users.

| Column          | Type             | Constraints   |
| --------------- | ---------------- | ------------- |
| Id              | uniqueidentifier | PK            |
| FirstName       | nvarchar(100)    | Required      |
| LastName        | nvarchar(100)    | Required      |
| Email           | nvarchar(255)    | Unique        |
| PasswordHash    | nvarchar(max)    | Required      |
| PhoneNumber     | nvarchar(20)     | Nullable      |
| ProfileImageUrl | nvarchar(500)    | Nullable      |
| RoleId          | int              | FK → Roles.Id |
| IsActive        | bit              | Default = 1   |
| CreatedAt       | datetime         | Required      |

### Relationship

```text
Role (1) -------- (N) Users
```

---

# Companies

Stores company information.

| Column      | Type             | Constraints |
| ----------- | ---------------- | ----------- |
| Id          | uniqueidentifier | PK          |
| Name        | nvarchar(200)    | Required    |
| Description | nvarchar(max)    | Nullable    |
| Website     | nvarchar(300)    | Nullable    |
| LogoUrl     | nvarchar(500)    | Nullable    |
| CreatedAt   | datetime         | Required    |

---

# RecruiterCompanies

Maps recruiters to companies.

| Column      | Type             | Constraints       |
| ----------- | ---------------- | ----------------- |
| Id          | uniqueidentifier | PK                |
| RecruiterId | uniqueidentifier | FK → Users.Id     |
| CompanyId   | uniqueidentifier | FK → Companies.Id |

### Relationship

```text
Recruiters (M) -------- (N) Companies
```

---

# CandidateProfiles

Stores candidate-specific information.

| Column            | Type             | Constraints   |
| ----------------- | ---------------- | ------------- |
| Id                | uniqueidentifier | PK            |
| UserId            | uniqueidentifier | FK → Users.Id |
| Headline          | nvarchar(250)    | Nullable      |
| Summary           | nvarchar(max)    | Nullable      |
| YearsOfExperience | int              | Nullable      |
| CurrentPosition   | nvarchar(150)    | Nullable      |
| LinkedInUrl       | nvarchar(300)    | Nullable      |
| GithubUrl         | nvarchar(300)    | Nullable      |

### Relationship

```text
Users (1) -------- (1) CandidateProfiles
```

---

# Skills

Stores available skills.

| Column | Type          | Constraints |
| ------ | ------------- | ----------- |
| Id     | int           | PK          |
| Name   | nvarchar(100) | Unique      |

### Example Skills

```text
.NET
ASP.NET Core
Node.js
MongoDB
SQL Server
Redis
RabbitMQ
Docker
Azure
AWS
```

---

# CandidateSkills

Many-to-many relation between candidates and skills.

| Column             | Type |
| ------------------ | ---- |
| CandidateProfileId | FK   |
| SkillId            | FK   |

### Relationship

```text
CandidateProfiles (M) -------- (N) Skills
```

---

# Jobs

Stores job postings.

| Column         | Type             | Constraints   |
| -------------- | ---------------- | ------------- |
| Id             | uniqueidentifier | PK            |
| CompanyId      | uniqueidentifier | FK            |
| Title          | nvarchar(200)    | Required      |
| Description    | nvarchar(max)    | Required      |
| Requirements   | nvarchar(max)    | Nullable      |
| Location       | nvarchar(150)    | Nullable      |
| EmploymentType | nvarchar(50)     | Required      |
| SalaryMin      | decimal(18,2)    | Nullable      |
| SalaryMax      | decimal(18,2)    | Nullable      |
| IsRemote       | bit              | Default = 0   |
| Status         | nvarchar(20)     | Required      |
| PostedBy       | uniqueidentifier | FK → Users.Id |
| CreatedAt      | datetime         | Required      |

### Relationship

```text
Companies (1) -------- (N) Jobs

Recruiters (1) -------- (N) Jobs
```

---

# JobSkills

Required skills for a job.

| Column  | Type |
| ------- | ---- |
| JobId   | FK   |
| SkillId | FK   |

### Relationship

```text
Jobs (M) -------- (N) Skills
```

---

# CVFiles

Stores uploaded CV files.

| Column     | Type             | Constraints |
| ---------- | ---------------- | ----------- |
| Id         | uniqueidentifier | PK          |
| UserId     | uniqueidentifier | FK          |
| FileName   | nvarchar(255)    | Required    |
| FilePath   | nvarchar(500)    | Required    |
| FileSize   | bigint           | Required    |
| UploadedAt | datetime         | Required    |

### Relationship

```text
Users (1) -------- (N) CVFiles
```

---

# Applications

Stores job applications.

| Column      | Type             | Constraints |
| ----------- | ---------------- | ----------- |
| Id          | uniqueidentifier | PK          |
| JobId       | uniqueidentifier | FK          |
| CandidateId | uniqueidentifier | FK          |
| CVFileId    | uniqueidentifier | FK          |
| Status      | nvarchar(30)     | Required    |
| MatchScore  | decimal(5,2)     | Nullable    |
| AppliedAt   | datetime         | Required    |

### Status Values

```text
Pending
UnderReview
InterviewScheduled
Accepted
Rejected
Withdrawn
```

### Relationship

```text
Jobs (1) -------- (N) Applications

Candidates (1) -------- (N) Applications
```

---

# Interviews

Stores interview schedules.

| Column        | Type             | Constraints |
| ------------- | ---------------- | ----------- |
| Id            | uniqueidentifier | PK          |
| ApplicationId | uniqueidentifier | FK          |
| ScheduledDate | datetime         | Required    |
| MeetingLink   | nvarchar(500)    | Nullable    |
| Notes         | nvarchar(max)    | Nullable    |
| Status        | nvarchar(30)     | Required    |

### Relationship

```text
Applications (1) -------- (N) Interviews
```

---

# Notifications

Stores in-app notifications.

| Column    | Type             | Constraints |
| --------- | ---------------- | ----------- |
| Id        | uniqueidentifier | PK          |
| UserId    | uniqueidentifier | FK          |
| Title     | nvarchar(200)    | Required    |
| Message   | nvarchar(max)    | Required    |
| IsRead    | bit              | Default = 0 |
| CreatedAt | datetime         | Required    |

### Relationship

```text
Users (1) -------- (N) Notifications
```

---

# RefreshTokens

Stores refresh tokens for authentication.

| Column     | Type             | Constraints |
| ---------- | ---------------- | ----------- |
| Id         | uniqueidentifier | PK          |
| UserId     | uniqueidentifier | FK          |
| Token      | nvarchar(max)    | Required    |
| ExpiryDate | datetime         | Required    |
| IsRevoked  | bit              | Default = 0 |

### Relationship

```text
Users (1) -------- (N) RefreshTokens
```

---

# AIAnalysis

Stores AI-generated analysis results.

| Column             | Type             | Constraints |
| ------------------ | ---------------- | ----------- |
| Id                 | uniqueidentifier | PK          |
| ApplicationId      | uniqueidentifier | FK          |
| ExtractedSkills    | nvarchar(max)    | Nullable    |
| ExperienceSummary  | nvarchar(max)    | Nullable    |
| MatchScore         | decimal(5,2)     | Nullable    |
| GeneratedQuestions | nvarchar(max)    | Nullable    |
| CreatedAt          | datetime         | Required    |

### Relationship

```text
Applications (1) -------- (1) AIAnalysis
```

---

# Relationship Summary

```text
Roles
 └── Users

Users
 ├── CandidateProfiles
 ├── CVFiles
 ├── Notifications
 ├── RefreshTokens
 ├── Applications
 └── Jobs

Companies
 ├── RecruiterCompanies
 └── Jobs

CandidateProfiles
 └── CandidateSkills

Skills
 ├── CandidateSkills
 └── JobSkills

Jobs
 ├── JobSkills
 └── Applications

Applications
 ├── Interviews
 └── AIAnalysis
```

---

# Future Extensions

The schema is designed to support future features:

* AI CV Parsing
* AI Job Matching
* Saved Jobs
* Chat System
* Video Interviews
* Email Tracking
* Analytics Dashboard
* Microservices Migration
* RabbitMQ Event Processing
* SignalR Real-Time Notifications
* Redis Caching
* Multi-Tenant Companies
* Audit Logging

```
```
