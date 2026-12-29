# Acceptance-test evidence status

**Runtime verification status: NOT RUN.** The preparation workspace does not
contain the .NET SDK. The execution attempt is recorded in
`execution-attempt.txt`. This is not evidence of passing tests.

The test runner is included in `Testing/AcceptanceTests.cs`. Execute it in a
fresh process with the supplied scripts to generate actual results and
transcripts in `acceptance-test-results.txt`.

| ID | Acceptance condition | Actual execution result |
|---|---|---|
| S01 | Display the four initial settings | Not run |
| S02 | Independently obtained module references identify the same object | Not run |
| S03 | Admin change to 200 appears in visitor management | Not run |
| S04 | Maintenance enabled: registration unavailable and security enabled | Not run |
| S05 | Maintenance disabled: registration available and security disabled | Not run |
| S06 | Reject 0 and 501 without changing capacity | Not run |
| S07 | Concurrent first access by 20 tasks yields one shared object | Not run |
| S08 | Invalid menu option does not terminate application | Not run |

S07 runs before the other tests to exercise cold initialization, rather than
only reading an instance that was created earlier.

Before submitting, confirm the generated evidence includes the actual PASS/
FAIL line for each test ID, the runtime, process ID, and final summary.
Update this status document with the observed result.
