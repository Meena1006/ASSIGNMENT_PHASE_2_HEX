# EquipWatch — Industrial Equipment Status Monitoring

C# / .NET 10 console application implementing the **Observer design pattern**.
No database, credentials, external APIs, or NuGet dependencies are required.
All equipment data, subscriptions and audit records are stored in memory.

## 1. How to run

Install the .NET 10 SDK. Confirm that the SDK is installed:

```bash
dotnet --list-sdks
```

Extract the ZIP, open the `EquipWatch` folder in VS Code or open
`EquipWatch.csproj` in Visual Studio, and run these commands from the folder
containing the project file:

```bash
dotnet build
dotnet run
```

To run the separate automated acceptance demonstration (O01–O10 and additional
edge cases):

```bash
dotnet run -- --demo
```

The runner uses real publishers and observers, checks console notifications,
subscriptions, audit records and machine state, prints PASS or FAIL, and exits
with code 0 on success or 1 on failure. It does not require NUnit or another
test framework. It starts with fresh state, independent of interactive sessions.

## 2. Project structure

| File | Responsibility |
|---|---|
| Program.cs | Selects interactive menu or acceptance demo |
| Models/Equipment.cs | Publisher: status, subscription list, notification loop |
| Models/EquipmentStatus.cs | Enum for allowed operating statuses and display conversion |
| Models/EquipmentNotification.cs | Immutable event data (ID, name, old/new status, timestamp) |
| Interfaces/IEquipmentObserver.cs | Common observer contract |
| Observers/MaintenanceObserver.cs | Warning and Stopped alerts only |
| Observers/DashboardObserver.cs | Displays all actual changes while subscribed |
| Observers/AuditObserver.cs | Stores subscribed events in memory |
| Observers/SafetyObserver.cs | Fourth independent observer, displays safety updates |
| Observers/FailingObserver.cs | Intentionally throws during notification |
| Services/EquipmentMonitoringService.cs | Equipment records and ID validation |
| Application/AppSetup.cs | Creates instances and initial subscriptions |
| Application/ConsoleMenu.cs | Console input, validation, output and failure demonstration |
| Tests/AcceptanceDemo.cs | Runs acceptance scenarios without extra packages |
| Diagrams/ClassDiagram.png | Class diagram |
| Diagrams/NotificationSequence.md | Mermaid sequence diagram |

## 3. Initial configuration

| Equipment | Name | Initial status | Initial observers |
|---|---|---|---|
| EQ101 | Hydraulic Press | Running | Maintenance, Dashboard, Audit |
| EQ102 | Packaging Conveyor | Running | Dashboard only |

Observer menu choices: 1 Maintenance, 2 Dashboard, 3 Audit, 4 Safety.

Status menu choices: 1 Running, 2 Warning, 3 Stopped, 4 Under Maintenance.

## 4. Console menu

1. Display equipment statuses
2. Subscribe an observer to equipment
3. Unsubscribe an observer
4. Change equipment status
5. Display subscriptions
6. Display audit history
7. Demonstrate observer failure handling
8. Exit

Enter an equipment ID when requested. IDs are case-insensitive and surrounding
spaces are trimmed. Unknown IDs, out-of-range selections, and empty input are
rejected; duplicate and absent subscriptions are handled without crashing.

## 5. Acceptance test walkthrough

Start a fresh interactive session. Follow the steps in order. Each comma
separates a separate console input; equipment ID and numeric choices are entered
when prompted.

| ID | Menu inputs | Expected behavior |
|---|---|---|
| O01 | 4, EQ101, 2 | Maintenance, dashboard and audit; history count 1 |
| O02 | 4, EQ101, 2 | Unchanged message; history count remains 1 |
| O03 | 3, EQ101, 1 | Maintenance unsubscribed |
| O04 | 4, EQ101, 3 | Dashboard and audit only; history count 2 |
| O05 | 4, EQ102, 2 | Dashboard only; history count remains 2 |
| O06 | 2, EQ102, 2 (repeat twice); then 5 | Already subscribed; EQ102 still has a single observer |
| O07 | 4, EQ999 | Validation error; no notification |
| O08 | 7 | EQ101 changes from Stopped to Running; failure reported, dashboard still receives event, status remains Running; history count 3 |
| O09 | 3, EQ101, 1 | Maintenance not subscribed; safe handling |
| O10 | 2, EQ101, 4; then 4, EQ101, 2 | Safety, dashboard and audit receive event; maintenance remains absent |

Use menu 6 to inspect audit history and menu 1 to inspect machine statuses after
the tests. For O06, an optional additional status change on EQ102 confirms
exactly one dashboard update. The automated runner performs that extra change.

Menu option 7 temporarily registers a failing test observer and places the
dashboard after it. The dashboard is guaranteed to run even if the user had
unsubscribed it earlier. The demonstration makes a real status change (Running
to Warning, or any other status to Running) and removes the temporary failing
observer afterward. Original dashboard membership is restored, although its
position in the subscription list may change. Audit records from this actual
status change are kept if audit is subscribed.

## 6. How the pattern works

1. A caller selects equipment and requests a status change.
2. The publisher checks the status is valid and different from its current value.
3. It commits the new status and creates an immutable EquipmentNotification.
4. The publisher iterates over a snapshot of its subscribed observers and invokes
   their Update method through IEquipmentObserver.
5. Each observer independently decides what to do with the notification.
6. A try/catch around each observer isolates exceptions and reports the failure.
   The loop continues and the equipment status is not rolled back.

The same observer instance can be registered with both machines. Every
Equipment instance owns its own List<IEquipmentObserver>. Registration uses
ReferenceEquals to prevent adding the same observer instance twice. AppSetup
creates one shared instance of each named observer, so each department appears
at most once per machine through the menu.

The fourth observer, SafetyObserver, implements the same contract. Only
application setup registers the additional module; the publisher does not
need to be changed.

## 7. Review questions

**1. What is the difference between a publisher and an observer?**

The publisher owns the changing state and informs interested subscribers.
An observer receives a notification and handles it according to its own
responsibility.

**2. Why should the publisher avoid depending directly on concrete consumers?**

It makes the code loosely coupled and supports the Open/Closed Principle.
A new observer can be added through the existing abstraction without editing
the notification algorithm.

**3. How does the application prevent duplicate notifications?**

Each equipment record checks object identity before registering an observer.
Duplicate subscriptions are rejected. Status assignments that match the current
status also return before creating a notification.

**4. What happens when one observer fails?**

Its exception is caught inside its own notification iteration. The failing
observer is identified in the console, other subscribed observers are still
invoked, and the already committed status is preserved.

**5. How would distributed notifications differ?**

A distributed event system may use a broker, queues, durable messages,
asynchronous consumption, retries, dead-letter queues and idempotency.
Network failures and delivery guarantees must be considered separately. This
project is a synchronous, single-process demonstration and does not provide
durable or guaranteed distributed delivery.

## 8. Design limits

- Data is lost when the application exits.
- Notifications run synchronously in registration order using a snapshot of
  subscribers at the start of the notification.
- The publisher is designed for the single-threaded console application, not
  concurrent status changes or multi-threaded subscriptions.
- Audit only records events for equipment to which it is subscribed.
- A failed observer is reported but not retried automatically.

## 9. Verification status

The source files and package structure were reviewed, but the .NET 10 SDK
was not available in the generation environment, so compilation and automated
acceptance execution have not been verified there. Run `dotnet build` and
`dotnet run -- --demo` locally with the .NET 10 SDK before submitting.
