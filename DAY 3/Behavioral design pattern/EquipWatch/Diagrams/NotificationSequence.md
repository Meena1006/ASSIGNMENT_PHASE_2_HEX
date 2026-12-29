# Notification sequence

```mermaid
sequenceDiagram
    actor Operator
    participant Menu as ConsoleMenu
    participant Service as EquipmentMonitoringService
    participant Subject as Equipment (Publisher)
    participant Obs as IEquipmentObserver

    Operator->>Menu: Select equipment and status
    Menu->>Service: GetEquipment(id)
    Service-->>Menu: Equipment
    Operator->>Menu: Subscribe observer
    Menu->>Subject: Subscribe(observer)
    Subject-->>Menu: Added or already registered
    Operator->>Menu: Change status
    Menu->>Service: ChangeStatus(id, newStatus)
    Service->>Subject: ChangeStatus(newStatus)
    alt Invalid status
        Subject-->>Service: ArgumentException
    else Same status
        Subject-->>Service: false (no event)
    else Actual change
        Subject->>Subject: Commit status and create notification
        loop Each registered observer
            Subject->>Obs: Update(notification)
            alt Observer throws
                Obs-->>Subject: Exception
                Subject->>Subject: Report failure; continue
            else Success
                Obs-->>Subject: Return
            end
        end
        Subject-->>Service: true
    end
    Service-->>Menu: Result or validation error
```
