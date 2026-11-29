# Automation Interface Tool

This application is a helper tool for automation engineers, designed to analyze, visualize, and generate code for PLC projects, with a focus on TwinCAT Mermaid graph and Sequential Function Charts (SFC).

## Core Features

1.  **PLC Project Analysis**:
    *   Parses and displays the structure of a TwinCAT project from various sources (`.tsproj`, `.xti`, OES XML).
    *   Analyzes `.modx` (CI-Planner) files to extract device data and relationships.

2.  **BMK Configuration Management**:
    *   Provides a dedicated editor to create, edit, and manage BMK (device identifier) configurations.
    *   Features cascading dropdowns to simplify the selection of `Peripheral` > `Vendor` > `Type`.

3.  **SFC Action Code Generation**:
    *   Automatically generates Structured Text (ST) code for SFC actions based on predefined templates.
    *   Uses the BMK configuration to map hardware and select the correct code template.
    *   Supports a wide variety of hardware, including cylinders, servos, robots, vision systems, and more.

4.  **Process Visualization and Editing**:
    *   Generates interactive [Mermaid](https://mermaid-js.github.io/mermaid/#/) diagrams from sequence data to create visual flowcharts.
    *   Provides tools to edit the sequence flow directly (add/delete nodes, add jumps).
	
## HMI view

1.  **Setting Page**:
    *   Prepare parameters for analyzing and generation.

    *   ![](media\SettingPage.png)
    *   P1.1.1

2.  **Main Page**:
    *   Parses and displays the structure of a TwinCAT project from various sources (`.tsproj`, `.ini`, `.modx`, `.cts`, OES XML, ci_planner).
    *   Analyzes `.modx` (CI-Planner) files to extract device data and relationships.
    *   Integrates with the project tree view for quick loading of configuration files and export to PLC program.

    *   ![](media\MainPage.png)
    *   P1.1.2

3.  **BMK Configuration Editor Page**:
    *   Provides a dedicated editor to create, edit, and manage BMK (device identifier) configurations for specifications.
    *   Features cascading dropdowns to simplify the selection of `Peripheral` > `Vendor` > `Type`.
    *   Prepare the data for generating the SFC.xml.

    *   ![](media\BMKConfigurationEditorPage.png)
    *   P1.1.3

4.  **Mermaid Graph Test Page**:
    *   Generates interactive [Mermaid](https://mermaid-js.github.io/mermaid/#/) diagrams from sequence data to create visual flowcharts.Just for testing.

    *   ![](media\MermaidGraphTestPage.png)
    *   P1.1.4


## How to Use the Application

### 1. Configure parameters Settings

The `Settings` page allows you to configure default file paths and application behavior. These settings are saved automatically when you navigate away from the page and are loaded when the application starts.

    *   ![](media\SettingPage.png)
    *   P1.1.1
	
*   **Theme**: Choose between `Light`, `Dark`, or the `Default` system theme.
*   **CI Planner File Path**: Set the default path to your `.modx` file. This is used by the `Analysis` function.
*   **OES XML File Path**: Set the default path for the OES XML file, which can be used for generating the project tree.
*   **TwinCAT Solution Path**: Specify the path to your TwinCAT project's `.sln` file. This is required for features that interact directly with the TwinCAT environment, like `Open in TwinCAT` and `Import to TwinCAT`.
*   **Export XML Path**: Define the default folder where generated SFC XML files will be saved.
*   **TwinCAT Type**: Select the version of TwinCAT you are using (e.g., `TwinCAT_3_1_4024`, `TwinCAT_3_1_4026`). This ensures compatibility when interacting with the project.
*   **PLC Open Sequence Folder**: Choose the method for determining the sequence folder path when generating code.
    *   `TREE_VIEW_REF`: Uses the folder structure from the application's tree view.
    *   `NEXEED_REF`: Searches the TwinCAT project directory to find the file path.

### 2. Model Tree Integration

The `Settings` page allows you to configure default file paths and application behavior. These settings are saved automatically when you navigate away from the page and are loaded when the application starts.

*   **Tree View Integration**:
    *   If your project structure (in the `Main` page's tree view) contains a `.csv` configuration file, simply **clicking on that file in the tree** will automatically load its contents into the Config Editor.

    *   ![](media\ModelTree.png)
    *   P1.1.1
	

### 3. Manage BMK Configurations

The **Config Editor** page is where you map your physical hardware (BMKs) to logical device types. This configuration is crucial for generating the correct action code.

*   **Navigate** to the `Config Editor` page using the navigation menu.

*   **Manual Editing**:
    *   **Add Row**: Click the `Add New Row` button to add an empty configuration line.
    *   **Select Device**: Use the cascading dropdowns to select the `Peripheral`, `Vendor`, and `Type`. The options are filtered based on your previous selection.
    *   **Enter BMK**: In the `BmkInput` field, enter the unique device identifier (e.g., `=A01-M715+K01`).
    *   **Delete Row**: Click the `Delete` button next to a row to remove it.
    *   **Clear All**: Click `Clear All` to remove all configuration rows.

    *   ![](media\BmKConfigurationEdit.png)
    *   P1.1.1

### 4. Analyze Project Data

*   On the `Main` page, select a sequence (Chain) from the project tree.
*   Use the **Analysis** button to parse associated files (like `.modx`) and link device data to the sequences.


    *   ![](media\OverView.png)
    *   P1.1.1
	
### 5. Visualize and Edit Sequences

*   Select a sequence (Chain) from the project tree.
*   Click **Generate Mermaid** to display a flowchart of the sequence.
*   Use the editing tools on the `Main` page to modify the flow (e.g., `Add Node`, `Delete Node`, `Add Alternative`).

### 6. Generate SFC Action Code

*   After visualizing a sequence, click **Table Generate**.
*   The tool uses the sequence data and the **BMK Configurations** you defined to generate the final SFC XML code.
*   The path to the generated file will be displayed, and you can then import it into your TwinCAT project.

### 7. Save Changes

*   Use **File -> Save Project** to save the entire project state, including the tree structure ,Oes file path,ci_planner file path and the current BMK configurations.

    *   ![](media\ProjectSave.png)
    *   P1.1.1
	
### 8. Open a Project

*   Go to **File -> Open Project** from the menu bar.
*   Select the root folder of your TwinCAT project.
*   The application will parse the project and display its structure in a tree view on the left.

## Main Commands

*   **Generate Tree**: Loads and displays the project structure.
*   **Analysis**: Analyzes `.modx` and other configuration files.
*   **Table Generate**: Generates the final SFC XML file from sequence data and BMK configurations.
*   **Generate Mermaid**: Creates a visual flowchart of the selected sequence.
*   **Import/Export (Config Editor)**: Manages BMK configurations via CSV files.

---
*This document provides a general overview. For specific details on code generation templates and logic, please refer to the `Helpers/ActionExpressionGenerator.cs` file.*
