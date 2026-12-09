# Kuete Vehicle Maintenance Lab 3

This small practice app validates a vehicle number and a positive maintenance cost. Valid entries appear in the session list. Reset clears the inputs, result and list. The app uses in-memory data for repeatable tests.

## Build and run

On Windows, install the .NET Framework 4.7.2 targeting pack and a .NET SDK compatible with VS 2019, or use Visual Studio 2019 with the .NET desktop development workload and the targeting pack.

In a VS Code PowerShell terminal on Windows with the SDK available:

```powershell
dotnet build .\KueteVehicleMaintenance.sln
dotnet test .\KueteMaintenanceTests\KueteMaintenanceTests.csproj --no-build
& ".\KueteMaintenanceApp\bin\Debug\net472\KueteMaintenanceApp.exe"
```

Use a decimal point for cost, for example 50.25. The automated tests use MSTest and CSV. If reporting for the assignment, run the tests in Visual Studio Test Explorer and capture the full IDE window. A VS Code terminal screenshot does not satisfy the main-window requirement.

## Assignment evidence

1. **Managed-code unit tests.** In Visual Studio, open the solution, build it, and run the two `Kuete` unit test methods in Test Explorer. Capture their listings, assertions and results. When the IDE exposes code coverage, run it against the managed tests and capture the results for `KueteMaintenanceApp`.
2. **Data-driven unit test.** Open `KueteMaintenanceCases.csv` and the `KueteCsvRecordReturnsExpectedStatus` method. Run it and capture the CSV, data binding and outcomes for its four rows.
3. **Coded UI Test.** In Visual Studio Enterprise 2019 on Windows, install the Coded UI Test component. Add a Coded UI Test Project (.NET Framework) named `KueteMaintenanceCodedUiTests`. Start the app, open Coded UI Test Builder, and record Reset, entering AA201BB and 50.25, and Add record. Generate a method named `KueteAddMaintenanceRecord`. Drag the assertion tool to the read-only Result box, select the property showing its displayed text, and assert `Saved`. Capture the generated actions, control map, assertion, and playback results. Name custom classes, namespaces, and generated/custom files with Kuete, using the IDE rename refactoring where appropriate. Keep the default handoff between generated and editable partial declarations intact.
4. **Data-driven Coded UI Test.** Add `KueteCodedUiCases.csv` to the coded UI test project, copy it to the output, and configure the legacy CSV `DataSource` and `DeploymentItem` for the recorded test if the matching ACE provider is available. Otherwise see the unit test’s direct CSV-reading approach for the input rows, subject to the lecturer’s required test format. Use the file's Vehicle and Cost columns for the generated method's input parameters, set the generated assertion's expected text from ExpectedStatus, and run the assertion after playback on each row. Reset before each row. Capture the data, parameter bindings, control map, assertion and resulting test run.

For all screenshots, leave Solution Explorer visible with a Kuete project name and keep the relevant panel and all important controls visible. Run the actual exercises before treating expected results as observed results.
