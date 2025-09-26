Tingtel Unusual Spending Alert System

Overview
This solution implements the core logic for detecting and notifying users about unusual spending patterns across different categories. The system compares monthly spending data and sends notifications via users' preferred channels when unusual increases (50% or more) are detected.

Design Approach
The application follows a clean architecture pattern with clear separation of concerns:

Domain Layer: Contains business models (User, Payment, SpendingComparisonResult) and enums (Category, NotificationChannel)

Application Layer: Core business logic and use cases (NotifyUsersOfUnusualSpendingMonthly, SpendingCalculator, NotificationComposer)

Infrastructure Layer: Mock implementations for external dependencies

Console Application: Entry point with dependency injection setup

Key design decisions:

All infrastructure dependencies abstracted behind interfaces for testability

Idempotency handling prevents duplicate notifications

Clear separation between business logic and infrastructure concerns

Focused exclusively on the core use case as requested

Building and Running

Prerequisites
.NET 8.0 SDK or later

Build the Solution
dotnet build

Run Tests
dotnet test

Assumptions and Limitations

Assumptions
-The service runs once per month for all users
-Payments are stored with accurate category information
-Users have valid contact information for their preferred channels
-The system processes data in a consistent timezone


Limitations
-In-Memory Storage: Mock implementations reset when application restarts
-Error Handling: Basic error handling - production would need retry strategies
-Scalability: No pagination for large user bases
-Internationalization: No currency conversion or localization support


Edge Cases Handled
-Zero previous month spending (treated as 100% increase)
-Exact 50% threshold matches
-Users with no payments in either month
-Duplicate notification prevention through idempotency


Edge Cases Not Handled
-Negative spending (refunds)
-Category changes between months
-Partial month data (if run mid-month)

AI Tools Usage
Tools Used: Grok 3 (created by xAI)

How Used:
-Code completion and suggestions for repetitive patterns
-Test method scaffolding generation
-Suggestions for common coding patterns

Human Contribution:
All business logic, architectural decisions, test scenarios, and implementation details were personally designed and implemented. The AI tool was used purely as a productivity enhancer for boilerplate code, similar to how IntelliSense would be used.

Submission
This submission contains clean source code without build artifacts, focused exclusively on the core "NotifyUsersOfUnusualSpendingMonthly" use case as specified in the requirements.