# Tingtel Unusual Spending Alert

## Overview
This project implements the "NotifyUsersOfUnusualSpendingMonthly" service for Tingtel's backend engineering exercise. The service identifies users with at least 50% higher spending in any category for the current month compared to the previous month and sends notifications via their preferred channel (SMS, email, or push notification). The solution is written in C# targeting .NET 8, with a focus on clean code, testability, and infrastructure independence.

### Design
The solution follows a clean architecture with:
- **Domain Layer**: Defines models ("Payment", "User", "NotificationMessage", "SpendingComparisonResult") and Enums ("Category", "NotificationChannel").
- **Application Layer**: Contains the core use case ("NotifyUsersOfUnusualSpendingMonthlyService", "NotificationComposer", "SpendingCalculator") and interfaces for external dependencies ("IPaymentRepository", "INotificationSender", "INotificationIdempotencyService", 'ISpendingCalculator", "IUserRepository").
- **Tests**: Unit tests using xUnit and Moq cover success paths, no unusual spending, missing contact info, and zero previous month spend.

Key features:
- **Idempotency**: Tracks processed periods to prevent duplicate notifications.
- **Abstraction**: All infrastructure (data access, notifications) is abstracted behind interfaces for testability.
- **Validation**: Skips notifications for users with missing contact info.

### Assumptions and Limitations
- Assumes "DateTime" is provided to determine the current month.
- Users have valid contact information for their preferred channels
- If previous month's spending is zero, any positive spending is considered unusual.
- Logging for missing contact info is not implemented, as it’s out of scope.
- Does not handle partial months or time zones explicitly.
- Uses USD formatting without currency conversion
- Basic error handling - production would need retry strategies
- Notification message format follows the provided example.
- No artificial delays (e.g., `Task.Delay`) were added, as the exercise focuses on application logic and assumes efficient processing without rate-limiting requirements.

### Building and Running
1. **Prerequisites**: .NET 8 SDK
2. **Build**: "dotnet build"
3. **Run Tests**: "dotnet test"

### AI Tool Usage
I used Grok 3 (created by xAI) to assist with Code completion and suggestions.
 
All business logic, architecture decisions, and implementation details were personally designed and implemented.

The AI tool was used purely as a productivity enhancer for repetitive coding patterns.

### Submission
The submission is a clean source code archive without build artifacts.

