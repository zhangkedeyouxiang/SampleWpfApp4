# Automation Interface Tool

This application is a helper tool for automation engineers, designed to analyze, visualize, and generate code for PLC projects, with a focus on TwinCAT and Sequential Function Charts (SFC).

## Core Features

1.  **PLC Project Analysis**:
    *   Parses and displays the structure of a TwinCAT project from various sources (`.tsproj`, `.xti`, OES XML).
    *   Analyzes `.modx` (CI-Planner) files to extract device data and relationships.

2.  **BMK Configuration Management**:
    *   Provides a dedicated editor to create, edit, and manage BMK (device identifier) configurations.
    *   Features cascading dropdowns to simplify the selection of `Peripheral` > `Vendor` > `Type`.
    *   Supports importing and exporting configurations as `.csv` files.
    *   Integrates with the project tree view for quick loading of configuration files.

3.  **SFC Action Code Generation**:
    *   Automatically generates Structured Text (ST) code for SFC actions based on predefined templates.
    *   Uses the BMK configuration to map hardware and select the correct code template.
    *   Supports a wide variety of hardware, including cylinders, servos, robots, vision systems, and more.

4.  **Process Visualization and Editing**:
    *   Generates interactive [Mermaid](https://mermaid-js.github.io/mermaid/#/) diagrams from sequence data to create visual flowcharts.
    *   Provides tools to edit the sequence flow directly (add/delete nodes, add jumps).

## How to Use the Application

### 1. Open a Project

*   Go to **File -> Open Project** from the menu bar.
*   Select the root folder of your TwinCAT project.
*   The application will parse the project and display its structure in a tree view on the left.

### 2. Manage BMK Configurations

The **Config Editor** page is where you map your physical hardware (BMKs) to logical device types. This configuration is crucial for generating the correct action code.

*   **Navigate** to the `Config Editor` page using the navigation menu.

*   **Manual Editing**:
    *   **Add Row**: Click the `Add New Row` button to add an empty configuration line.
    *   **Select Device**: Use the cascading dropdowns to select the `Peripheral`, `Vendor`, and `Type`. The options are filtered based on your previous selection.
    *   **Enter BMK**: In the `BmkInput` field, enter the unique device identifier (e.g., `=A01-M715+K01`).
    *   **Delete Row**: Click the `Delete` button next to a row to remove it.
    *   **Clear All**: Click `Clear All` to remove all configuration rows.

*   **Import/Export**:
    *   **Export**: Click `Export to File` to save the current configuration list as a `.csv` file. This is useful for backup or sharing.
    *   **Import**: Click `Import from File` to open a file dialog and select a `.csv` file to load. The editor will be populated with the data from the file.

*   **Tree View Integration**:
    *   If your project structure (in the `Main` page's tree view) contains a `.csv` configuration file, simply **clicking on that file in the tree** will automatically load its contents into the Config Editor.

### 3. Configure Settings

The `Settings` page allows you to configure default file paths and application behavior. These settings are saved automatically when you navigate away from the page and are loaded when the application starts.

*   **Theme**: Choose between `Light`, `Dark`, or the `Default` system theme.
*   **CI Planner File Path**: Set the default path to your `.modx` file. This is used by the `Analysis` function.
*   **OES XML File Path**: Set the default path for the OES XML file, which can be used for generating the project tree.
*   **TwinCAT Solution Path**: Specify the path to your TwinCAT project's `.sln` file. This is required for features that interact directly with the TwinCAT environment, like `Open in TwinCAT` and `Import to TwinCAT`.
*   **Export XML Path**: Define the default folder where generated SFC XML files will be saved.
*   **TwinCAT Type**: Select the version of TwinCAT you are using (e.g., `TwinCAT_3_1_4024`, `TwinCAT_3_1_4026`). This ensures compatibility when interacting with the project.
*   **PLC Open Sequence Folder**: Choose the method for determining the sequence folder path when generating code.
    *   `TREE_VIEW_REF`: Uses the folder structure from the application's tree view.
    *   `NEXEED_REF`: Searches the TwinCAT project directory to find the file path.

### 4. Analyze Project Data

*   On the `Main` page, select a sequence (Chain) from the project tree.
*   Use the **Analysis** button to parse associated files (like `.modx`) and link device data to the sequences.

### 5. Visualize and Edit Sequences

*   Select a sequence (Chain) from the project tree.
*   Open **Mermaid graph** to display the selected sequence's flowchart.
*   Changes in **Mermaid code** refresh the graph after a 700 ms pause. Graph edits update the selected sequence's code without triggering a render loop.
*   Use the editing tools on the `Main` page to modify the flow (e.g., `Add Node`, `Delete Node`, `Add Alternative`).

#### Mermaid Runtime Resources

*   Microsoft Edge WebView2 Runtime must be installed.
*   The project copies the entire `wwwroot` directory into build and publish outputs. Keep it alongside the application executable when deploying.
*   Mermaid is loaded locally from `wwwroot/js/vendor/mermaid.min.js`; the graph does not require CDN access.
*   Initialization checks the HTML, editor script, Mermaid library and stylesheet. Detailed initialization failures are recorded in **Shared Log Output**.
*   No selected sequence means an empty graph; select a sequence to display its code.

### 6. Generate SFC Action Code

#### PLC Node Table

The left tab group contains **Source tree**, **Mermaid code**, and **PlcNodeTypeTable**.
The PLC table starts empty. Add or delete a selected node, or import/export the nine-column CSV format:
`Id,NodeType,Name,BMK,CommandIdx,Comment,Peripheral,Vendor,Type`.

*   CSV import offers replace, append, or cancel. Failed imports leave the existing list unchanged; duplicate imported IDs are reassigned.
*   **OES configuration import** in **PlcNodeTypeTable** loads an OpConHMI XML file and offers replace, append, or cancel after parsing. Invalid or empty imports leave existing rows unchanged. It does not modify the source tree or Mermaid diagram.
*   OES mapping: a Unit with child Units and at least one nonempty `chainName` in its own ChainAnalysis becomes one `CallUnit`, using the Unit name for Name and BMK and leaving CommandIdx blank. This includes Units owning only `SqC` or `SqM` chains; intermediate containers without their own named chains are traversed only. Entries with a nonempty `chainName` become `CallSequence`, except names starting with `SqC` or `SqM`, which are excluded (case-insensitive). `SqS` names receive their direct owning Unit prefix, for example `Dispensing.SqS_Dispensing_Run`; other chain names remain unchanged. A leaf Unit's `CommandChain` entries without `chainName` become `Action`, using the owning Unit name as the initial BMK, command `id` as `CommandIdx`, and command `name` as Comment. A leaf Unit without chains or commands is retained as an Action with a blank command index; a Unit containing only excluded chains is not converted to an Action. Views, manual functions, conditions, global object types and I/O metadata are not PLC table nodes.
*   OES row IDs are assigned independently of local command IDs; repeated commands are retained. Review the inferred BMK and complete missing Peripheral, Vendor, Type, or command index values manually. A missing command index stays blank, not zero; an explicit command ID of zero is preserved.
*   Clear removes all PLC nodes after confirmation and is disabled for an empty table. It does not change Mermaid or relation data.
*   Action names are generated from `BMK_CommandIdx`. An incomplete Action shows BMK alone until its command index is filled in. Edit BMK and CommandIdx rather than Name for Action nodes.
*   Peripheral, Vendor, and Type are cascading selections for Action nodes, populated from `Configs/PeripheralsData.json`.
*   Export uses UTF-8 with BOM and supports quoted commas, quotes, and multiline comments.
*   The PLC catalog is shared across sequences within the project. **File -> Save Project** includes its nine data fields in the project JSON, and **Open Project** restores the list and cascading selections. Older project files without `PlcNodes` load an empty PLC list. Closing a project clears its PLC list. CSV import/export remains available separately.
*   Graph Add Node, Rename, and node double-click open a name dialog populated from this catalog, with collapsible NodeType groups including imported `CallUnit` nodes. Selection or typed matching names show the corresponding comment; custom nonempty names are allowed.
*   Mermaid text changes update relation rows after the 700 ms pause; graph changes update text and relation rows immediately. Matching PLC node comments are copied to relation rows.
*   Committed relation-table edits, imports and row additions/deletions regenerate Mermaid using the existing time-based table generator. It generates TD graphs and does not preserve arbitrary Mermaid styling or edge labels. Switching sequences does not reparse and overwrite saved table data.

Run the focused CSV/model checks with `dotnet run --project Tests/PlcNodes.SmokeTests/PlcNodes.SmokeTests.csproj` from the workspace root.
Run just the OES parsing and incomplete-field round-trip checks with `dotnet run --project Tests/PlcNodes.SmokeTests/PlcNodes.SmokeTests.csproj --no-restore -- --oes-only`.

*   After visualizing a sequence, click **Table Generate**.
*   The tool uses the sequence data and the **BMK Configurations** you defined to generate the final SFC XML code.
*   The path to the generated file will be displayed, and you can then import it into your TwinCAT project.

### 7. Save Changes

*   Use **File -> Save Project** to save the entire project state, including the tree structure and the current BMK configurations.

## Main Commands

*   **Generate Tree**: Loads and displays the project structure.
*   **Analysis**: Analyzes `.modx` and other configuration files.
*   **Table Generate**: Generates the final SFC XML file from sequence data and BMK configurations.
*   **Generate Mermaid**: Creates a visual flowchart of the selected sequence.
*   **Import/Export (Config Editor)**: Manages BMK configurations via CSV files.

---
*This document provides a general overview. For specific details on code generation templates and logic, please refer to the `Helpers/ActionExpressionGenerator.cs` file.*
