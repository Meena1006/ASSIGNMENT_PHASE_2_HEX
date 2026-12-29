# FacilityCare — Centralized Facility Configuration Management

**Assignment 01 — Singleton Design Pattern**  
C# | .NET 10 Console Application | In-memory data

## 1. Prerequisites

- .NET 10 SDK (not just the runtime).
- Visual Studio 2026 with .NET 10 support, or VS Code with the C# extension.
- No database, network service or third-party packages are needed.

## 2. How to run

1. Extract the ZIP and open the `FacilityCare` folder in a terminal or IDE.
2. Check the installed SDK:
   ```bash
   dotnet --version
   dotnet --list-sdks
   ```
   A 10.0 SDK must be installed.
3. Build and run:
   ```bash
   dotnet build
   dotnet run
   ```

The main menu allows an administrator to display the settings, change capacity,
change maintenance mode, inspect the visitor and security modules, verify object
identity, or exit.

### Initial settings

| Setting | Value |
|---|---|
| Facility name | Harmony Business Park |
| Maximum visitor capacity | 150 |
| Maintenance mode | Disabled |
| Security desk extension | 101 |

## 3. Project structure

```text
FacilityCare/
├── FacilityCare.csproj
├── Program.cs
├── Configuration/
│   └── FacilityConfiguration.cs
├── Modules/
│   ├── VisitorManagementModule.cs
│   ├── MaintenanceModule.cs
│   └── SecurityModule.cs
├── Application/
│   └── ConsoleMenu.cs
├── Testing/
│   ├── SingletonVerification.cs
│   └── AcceptanceTests.cs
├── Documentation/
│   ├── class-diagram.png
│   └── class-diagram.dot
├── Evidence/
│   ├── acceptance-test-status.md
│   └── execution-attempt.txt
├── RunAcceptanceTests.ps1
├── run-acceptance-tests.sh
└── README.md
```

## 4. Original problem and design solution

If every module created its own configuration object, changing maintenance
mode in one copy would not change the others. Visitor management might allow
registrations while security reports maintenance in progress. Duplicated
settings also consume unnecessary memory and make configuration changes
harder to coordinate.

FacilityConfiguration implements Singleton. Each module independently accesses
FacilityConfiguration.Instance, so all three store a reference to the very same
object. A change made through the Maintenance module becomes visible when the
other modules next read that shared object's properties.

The pattern is creational because it governs how an object is created and how
callers obtain that object. Rather than constructing arbitrary configuration
objects, callers obtain the one controlled instance.

## 5. Design decisions

### Private constructor and sealed class

The constructor is private, so ordinary external callers cannot instantiate
FacilityConfiguration using new. The class is sealed to avoid subclassing it.
Only the internal lazy-initialization factory constructs the object.

### Thread-safe lazy initialization

```csharp
private static readonly Lazy<FacilityConfiguration> SharedInstance =
    new(() => new FacilityConfiguration(),
        LazyThreadSafetyMode.ExecutionAndPublication);

public static FacilityConfiguration Instance => SharedInstance.Value;
```

Lazy<T> delays construction until the first access to Value.
ExecutionAndPublication makes that initialization thread-safe: one thread
executes the factory, and other callers obtain the published instance. This
avoids an unsafe check-then-create implementation.

### Object identity

ReferenceEquals(a, b) checks whether two object references identify the same
object; it does not simply compare their property values. Each module owns its
own reference obtained independently from the static Instance property.

### Configuration encapsulation and validation

Facility name and security extension are fixed read-only properties. Visitor
capacity and maintenance mode have private setters and controlled update
methods. Capacity changes outside 1–500 are rejected before assignment.
The menu handles both invalid input and invalid values without terminating.

### Administrative access

This is an administrative console demonstration. The menu allows maintenance
and capacity changes through the Maintenance module. It assumes the person
running the demo is authorized. It does not implement logins, passwords,
role-based access control or real visitor-capacity tracking because those are
outside the assignment. Registration availability reflects maintenance mode,
not a current visitor count.

### Module relationships

Open [Documentation/class-diagram.png](Documentation/class-diagram.png).
The relationship arrows from the three modules all end at one configuration
object. The diagram also shows the Instance access mechanism and the private
constructor.

## 6. Acceptance tests and evidence

Run the automated acceptance tests in a **new process**:

```bash
dotnet run -- --acceptance-tests
```

A successful run returns exit code 0; a failed run returns exit code 1.
The runner uses the real console menu with scripted input and records the
actual output alongside each assertion result. No external test framework
is required.

S07 intentionally runs **first**. Twenty tasks signal readiness and wait on a
shared gate, which is released only after all twenty are ready. Each then
requests the Singleton independently. The runner checks that all returned
references refer to the same object. No module is constructed, and Instance
is not accessed, before the gate is released.

Option 6 in the interactive menu also verifies all three module references
and twenty concurrent requests. Since the modules have already initialized
the object, that menu option verifies concurrent retrieval, not cold
initialization. The standalone S07 test is the cold-start verification.
Thread scheduling is nondeterministic, but the gate avoids sequentially
submitting already-completed requests.

### Generate the submission evidence file

Windows PowerShell, from the project folder:

```powershell
.\RunAcceptanceTests.ps1
```

Linux/macOS:

```bash
bash ./run-acceptance-tests.sh
```

Both scripts save the real test output to
`Evidence/acceptance-test-results.txt`. Review the file and confirm S01–S08
all pass before submitting the ZIP. A real run must replace the pending
evidence status included in the supplied draft. Do not claim results from a
run you have not performed.

| ID | Verified condition |
|---|---|
| S01 | All four initial settings appear in the configuration display. |
| S02 | Three independently obtained module references are identical. |
| S03 | Changing capacity to 200 updates the visitor module's display. |
| S04 | Enabling maintenance closes registration and security displays enabled. |
| S05 | Disabling maintenance reopens registration and security displays disabled. |
| S06 | Both 0 and 501 are rejected; capacity remains 200. |
| S07 | 20 concurrent requests in a fresh process return the same object. |
| S08 | Invalid menu selection is rejected and the menu continues to handle input. |

## 7. Limitations

- Singleton scope is one running process in this application; configurations
  are not shared between separate processes or machines.
- Data is in memory and resets to the defaults on each application restart.
- Lazy<T> makes construction safe but does not automatically make future state
  changes thread-safe. Here updates are sequential through the console menu.
  If modules began changing settings concurrently, synchronization or an
  immutable configuration snapshot approach would be needed.
- Global shared state can increase coupling and complicate isolated tests.
- A real multi-server deployment should use a shared configuration store or
  service with authentication, persistence, appropriate consistency guarantees
  and change propagation.

## 8. Review questions

**1. Why is duplicating the configuration object problematic?**  
Modules can read outdated or inconsistent settings because each modifies a
different object. That defeats the requirement for coordinated operations.

**2. How did you ensure only one instance can be created?**  
The private constructor controls construction. A static readonly Lazy<T>
with ExecutionAndPublication creates one instance on first request, and the
public Instance property returns it.

**3. How did you verify identity rather than equality of values?**  
ReferenceEquals compares the references obtained separately by the modules and
the concurrent workers. Two distinct objects with identical settings would
fail that check.

**4. What changes would be needed if FacilityCare ran on multiple servers?**  
A Singleton can provide a local configuration client or cache on each server,
but a common external source of truth is necessary. Servers must coordinate
updates and refresh their data to maintain consistency.

## 9. Verification status of this package

The source and ZIP structure were inspected, but the build and runtime
acceptance tests could not be executed in the preparation workspace because
the .NET SDK was not installed. See Evidence/execution-attempt.txt for the
actual attempt and Evidence/acceptance-test-status.md for the pending status.
The supplied project must be built and run with .NET 10 before submission.
