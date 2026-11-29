% PlcSequenceGenerator
% Bosch Manufacturing Solutions
% 2025-07-23

# Automatically Generate SFC Software Tool
## Brief introduction
This application is a helper tool for automation engineers, designed to analyze, visualize, and generate code for PLC projects, with a focus on TwinCAT3/CodeSys3, Mermaid graph and Sequential Function Charts (SFC).
We can use this software tool to generate PLC sequences base on the cycle time chart(Ciros-planner edit).

## Core Features

### Ciros-planner Project Analysis
* Parses and displays the structure of a Ciros-planner project(cycle time chart) from various sources (`.modx`, `.ini`, `.cts`).
* Analyzes `.modx` (Ciros-Planner) files to extract device data and relationships.
* Select the cycle time chart area to generate the SFC.

### BMK Configuration Management
* Provides a dedicated editor to create, edit, and manage BMK (device identifier) configurations.
* Features cascading dropdowns to simplify the selection of `Peripheral` > `Vendor` > `Type`.
* Supports a wide variety of hardware, including cylinders, servos, robots, vision systems, and more.
* Uses the BMK configuration to map hardware and select the correct code template.

### SFC.xml file Generation
* Automatically generates SFC PLCopen xml based on predefined templates(IEC61131).

### Process Visualization and Editing
* Generates interactive [Mermaid](https://mermaid-js.github.io/mermaid/#/) diagrams from sequence data to create visual flowcharts.
* Provides tools to edit the sequence flow directly (exampl:add/delete nodes, add/remove alternative/parallel).
	
## HMI view

### Main Page
Main page for the software tool.

![](media_auto\MainPage.png)

Main part:

* 1：Menu bar
* 2：tool bar
* 3：sequence tree area
* 4：data table area
* 5：Mermaid code area
* 6：Mermaid graph area
* 7：Log bar

Main Commands

*   **OpenTC**: Open Twincat plc program.
*   **Analysis**: Analyzes `.modx` and other configuration files.
*   **Generate**: Generates the final SFC XML file from sequence data and BMK configurations.
*   **ImportTC**: Import SFC to Twincat plc program.
*   **Generate Mermaid**: Creates a visual flowchart of the selected sequence use Mermaid graph plugin.
*   **Mermaid graph code operation**: Add/delete node/parallel/alternative for mermaid graph code.Can influence the SFC generation.

### BMK Configuration Editor Page
The `Config Editor` page is where you map your physical hardware (BMKs) to logical device types. This configuration is crucial for generating the correct action code.

You don't need to fill all the bmk and peripheral in this page,only special peripheral need to be fill here,for more information see chaptor 2.3.

* Provides a dedicated editor to create, edit, and manage BMK (device identifier) configurations for specifications.
![](media_auto\BMKConfigurationEditorPage.png)

### Mermaid Graph Test Page
Generates interactive [Mermaid](https://mermaid-js.github.io/mermaid/#/) diagrams from sequence data to create visual flowcharts.Just for testing.

![](media_auto\MermaidGraphTestPage.png)

### Setting Page
The `Settings` page allows you to configure default file paths and application behavior. These settings are saved automatically when you navigate away from the page and are loaded when the application starts.

* Prepare parameters for analyzing and generation.

![](media_auto\SettingPage.png)

# How to Use the Application

## Parameters Settings

The `Settings` page allows you to configure default file paths and application behavior. These settings are saved automatically when you navigate away from the page and are loaded when the application starts.

![](media_auto\SettingPageEdit.png)

### Main prarmeters

*   **Theme**: Choose between `Light`, `Dark`, or the `Default` system theme for software display.
*   **CI Planner File Path**: Set the default path to your `.modx` file. This is used by the `Analysis` function.
*   **OES XML File Path**: Set the default path for the OES XML file, which can be used for generating the project tree.
*   **TwinCAT Solution Path**: Specify the path to your TwinCAT project's `.sln` file. This is required for features that interact directly with the TwinCAT environment, like `Open in TwinCAT` and `Import to TwinCAT`.
*   **Export XML Path**: Define the default folder where generated SFC XML files will be saved.
*   **TwinCAT IDE Type**: Select the version of TwinCAT you are using (e.g., `TwinCAT_VS2013`, `TwinCAT_VS2019`, `TwinCAT_Shell`). This ensures compatibility when interacting with the project.
*   **PLC Open Sequence Folder**: Choose the method for determining the sequence folder path when generating code.
    *   `NEW_ADD_TREE`: Uses the folder structure from the application's tree view.

    ![](media_auto\Set_NewAddTree.png)
    *   `NEXEED_TREE`: Searches the TwinCAT project directory to find the file path at Nexeed project.

    ![](media_auto\Set_NexeedTree.png)
    *   `NONE_FOLDER`: None folder, just export SFC to root plc folder.

    ![](media_auto\Set_NoTree.png)

Note: The cts folder needs to contain three files, namely: *.modx/cts/ini files. Generally, modx and ini files are included by default. The cts files need to be exported as shown in the cirosPlanner export image below:

![](media_ciros\ExportCts.png)

##  Sequence Tree Integration(plcopen xml folder)

   If your project structure (in the `Main` page's tree view) contains a `config.xml` configuration file(fron OES/CPS project's HMI folder), simply clicking on that **Tree item** in the menu will automatically load its contents into the Config Editor.

### Integration steps:

   * 1.generating steps: First select a nexeed config.xml file;Second push the `generate tree`button
   ![](media_auto\GenerateSequenceTree.png)
	
   * 2.add/delete folder and sequence: select the folder in the tree 
   ![](media_auto\GenerateSequenceTree2.png)

   * 3.Click the menu bar to add/delete the corresponding Folder/Sequence
   ![](media_auto\GenerateSequenceTree3.png)

Note: If there is no config.xml file ,you can manually creat the struct from step 2.

##  Config Special BMK Configurations

###  Why edit special peripheral BMKs:

Some different peripherals may share the same BMK code (the BMK code for peripherals is not fixed). For example, Wp102M711 could be a servo or a press. To generate the correct code, we need to fill out this matching table to ensure the BMK corresponds correctly to the peripheral. 

However, for commonly used peripherals, the BMK is actually fixed, so for these common peripherals, we don’t need to fill out this table. For example, servos and cylinders: LocxxxM2xx/LocxxxM3xx/LocxxxM4xx/LocxxxM5xx all represent cylinders, corresponding to lift/horizontal/gripper/rotary cylinders respectively; LocxxxM71x by default represents a servo motor. If a press or actuator also uses LocxxxM71x as its BMK, it is essential to fill out the corresponding table in the peripheral BMK binding interface. The program will prioritize recognizing the BMK in the interface and generate the corresponding code.

###  How to edit:

*   **Navigate** to the `Config Editor` page using the navigation menu.

*   **Manual Editing**:
    *   **Add Row**: Click the `Add New Row` button to add an empty configuration line.
    *   **Select Device**: Use the cascading dropdowns to select the `Peripheral`, `Vendor`, and `Type`. The options are filtered based on your previous selection.
    *   **Enter BMK**: In the `BmkInput` field, enter the unique device identifier (e.g., `=A01-M715+K01`).
    *   **Delete Row**: Click the `Delete` button next to a row to remove it.
    *   **Clear All**: Click `Clear All` to remove all configuration rows.

    *   ![](media_auto\BmKConfigurationEdit.png)

* BMK peripherals selectable in the program:
The peripherals listed in the following table can automatically generate the corresponding step chain actions. These peripherals are already integrated into the program. After selecting the relevant peripheral type and brand, you only need to enter the BMK code provided by the machinery.

  --------------------------------------------------------------------------
  **Peripheral**      **vendor**                     **Type**
  ------------------ ------------------------------ ------------------------
  Vision                Cognex                         Insight5000\
                                                      Insight7000/8400/Micro1000
 
  *                     Keyence                        Vs_L500CX\
                                                       Lj_X8000\
                                                       XG_X_2xxx\
                                                       TM-X5000                               
                       
  *                     TCP/IP                         Hikvision//VisionIpc

  *                     General                        Oms/Neurocheck5/Neurocheck6
					   
  Monitor               Burster                        Burster9307\
                                                       Burster9311

  *                     Kistler                        BL5867B/TL5877B0/TL5877

  Press                 Kistler                        MaXYmos_5847

  *                     Promess                        Sp_V5/Ufm5\
                                                       Rx

  LaserMarking          Keyence                        MDx

  *                     Foba                           MarkUs

  *                     Panasonic                      LP-V/LP-Z

  *                     Trumpf                         TrumpfLaser

  Welding               Trumpf                         TruTops_3D

  *                     Miyachi                        Mawa300b

  *                     IPG                            TrumpfLaser

  MeasureSensor          Keyence                       CL-EC100\
                                                       DL-EC1A(GT2/GT/IL/IG/IB/SK1000)\
                                                       DL-EC1A(IV2/IV3)\
                                                       DL-EC1A(IX)\
                                                       IV4-CU1/GCU1

  Robot                 KUKA                           KRC4

  *                     Staeubli                       Cs8c/Cs9

  *                     Abb                            IRC5

  *                     FANUC                          R30iB

  *                     Epson                          RC700

  *                     UR                             E-Series

  Screwer               Rexroth                        CS351\
                                                       Ke350

  *                     Weber                          C50S

  Printer               Zebra                          Zebra

  InputDevice           Captron                        CaptronSwitch

  BasMove               General                        BasMove3Pos

  Scanner               Keyence                        Sr1000/Sr2000/Sr750
  --------------------------------------------------------------------------
  : Peripherals which can choose in the software tools

See the image below: Simply add a row and then select the peripheral type.

![](media_auto\SetBmkConfig.png)

##  Setting Cts Diagram Generation Area And Generate The Data Table
Set the CTS chart generation area and generate a data table.

###  Area parameter settings:

Currently, only CTS chart areas can be divided, generating a single step chain.

* As shown in the figure below, I want to generate the flowchart in the red box and need to find the values of the corresponding four parameters: StartLine, StopLine, StartTime, and StopTime.

   ![](media_ciros\SetCtsArea.png)

* Enter the relevant data in the software: 
  First, select the PLC step chain in the Sequence tree that needs to be generated before filling in the parameters.

About the meaning of AddLine and DeleteLine parameters: 

* AddLine: Referring to the above CTS diagram, if we want to add certain non-adjacent action lines to the originally generated area, for example, the third line in the diagram, we can simply enter the number 3 in the software. If you want to add multiple lines, separate them with commas.

* DeleteLine: Similarly, referring to the above CTS diagram, if we want to exclude certain action lines in the original area, for example, lines 18 and 26 in the diagram, we can enter "18,26" in the software.

Note: When selecting regions, try to avoid actions that have no subsequent steps and make reasonable use of the AddLine/DeleteLine parameters.

###  Generating Data Tables:

After filling in the relevant parameters, click the `Analysis` button to generate the data table and Mermaid flowchart code.

![](media_auto\AnalyzeCommand.png)

##  Generate sfc based on the data table

### Generate stepping chain parameters:
After generating the data table, click the `Generate` button in the software to generate the stepping chain SFC. The log section will include the generated path.

![](media_auto\GenerateCommand.png)

##  Generate Mermaid Graph Flowchart Based on Data Table

### Parameters for Generating Flowchart:
When the `Analysis` button is clicked to generate the data table, Mermaid code is also generated. With the Mermaid code, we can click the `DisplayId` and `DisplayBmk` buttons to display the MermaidGraph flowchart.

![](media_auto\MermaidGraphDisplay.png)

Note: `DisplayId` shows the ID code of the action in the CTS diagram; `DisplayBmk` shows the BMK code we are familiar with, which is easier to understand.

##  Export the step chain to the Beckhoff Twincat PLC program

### Import into the Nexeed program
Parameter settings: On the `setting` page, you need to select the sequence tree structure as Nexeed_TREE if you import SFC to Nexeed PLC program;

![](media_auto\SequenceFoldSetNex.png)
            
After the setup is complete, click the `OpenTC` button to open the Beckhoff Twincat program that needs to be imported.

![](media_auto\ExportTcNex.png)
            
Then click the `ImportTC` button to import it to the screen corresponding to selectPath.

![](media_auto\ExportTcNexResult.png)

### Import into non-Nexeed program which have fodler
Parameter settings: In the `settings` page, you need to select NEW_ADD_TREE for the sequence tree struct.

![](media_auto\SequenceFoldSetNew.png)

After the setup is complete, click the `OpenTC` button to open the Beckhoff Twincat program you need to import, then click the `ImportTC` button to import it to the screen corresponding to selectPath. If the related folder does not exist, it will be created automatically.

![](media_auto\ExportTcNewResult.png)

##  Manually export the step chain to Inovance (InoAutoShop)/Rexroth (CtrolX) PLC program

### Import into the general program parameter steps:  

On the `settings` page, select the sequence tree structure as None_folder;

![](media_auto\SequenceFoldSetNone.png)

Directly open the corresponding PLC programming software, right-click on the folder where you want to import, select import PLCopenXML, and then choose the previously generated SFC file for InoAutoShop import.

Example image: For importing in Inovance InoAutoShop software, you need to configure the folder options as shown in the figure below, uncheck all options. 

![](media_inov\InoShopMenu.png)

![](media_inov\InoShopSet.png)

Right-click on the folder where you want to import, select import PLCopenXML, and then select the previously generated file.

![](media_inov\ImportSfc.png)

Example image: Here is the result for import. 

![](media_inov\InoShopImportResult.png)

##  Edit the program that generates calls between steps in the flowchart

 The current flowchart has a default code that involves calling a sub-step chain. Even if CTS is not analyzed, you can directly edit the step chain call logic. The program will recognize nodes with IDs starting with Sqs/sqc and automatically generate the step chain calls. Of course, if the flowchart is generated using CTS, step chain calls can also be added.

### Mermaid graph display mode: 
Mermaid flowcharts can be displayed according to either ID or BMK 

### Edit parameters: 
To edit a Mermaid flowchart, we need the node IDs shown on the chart.

### How to modify the flowchart

* Add/Delete nodes: Key parameters are `Node`/`PreviousNode`/`NextNode`. For example, in the figure below, if we want to insert `SqS_Module1_HOME_1[SqS_Module1_HOME]` between `PrepareStart_1` and `SqS_Module1_Cg_1`, we fill in the corresponding parameters and then click `AddNode`. 

 ![](media_auto\MermaidEdit.png)

 ![](media_auto\MermaidAddNode.png)

Note: 1.If adding a new node, add square brackets at the end, and fill in the BMK comment inside for BMK display.

2.This ID character must end with '_x', where x represents a number, and this number cannot duplicate an existing one.

* Add/Delete alternative Branches:
Key parameters: `PreviousNode`/`NextNode`. For example, in the diagram below, if we need to add a alternative from the `PrepareStart_1` node to `SqS_Module1_Cg_1`, fill in the corresponding parameters and then click `AddAlternative`.

 ![](media_auto\MermaidAddAlternative.png)

The generated effect is shown in the diagram below 

![](media_auto\MermaidAddAlterResult.png)

Note: In the mermaid graph chat flow,the start node of a alternative branch's shape is like a diamond, while the start node of a parallel branch's shape is a square.

* Add/Delete Parallel Branches:
Key parameters: `Node`/`PreviousNode`/`NextNode`. This is similar to `add node`. For example, in the diagram below, if we need to insert `SqS_Process1_HOME_1[SqS_Process1_HOME]` and `SqS_Module1_HOME_1` in parallel between `PrepareStart_1` and `SqS_Module1_Cg_1`, fill in the corresponding parameters and then click `AddNode`. 

Note: when adding a parallel branch, the new branch must have nodes above it.

![](media_auto\MermaidAddBranch.png)

The effect after adding is shown below.

![](media_auto\MermaidAddBranchResult.png)
            
* Switch Node Between Alternative/Parallel:

A parallel branch node can seamlessly be converted into a alternative branch node, but the reverse has conditions: each alternative branch under that node must include nodes.

Key parameter: `Node`. For example, as shown above, if I want to convert the starting point of the parallel branch `PrepareStart_1` into a alternative branch, just fill in the Node parameter as `PrepareStart_1`, as shown in the diagram below:

![](media_auto\MermaidChangeNode.png)

The diagram below shows the effect after conversion:

![](media_auto\MermaidChangeNodeResult.png)

### Export to Ladder Logic
By modifying the Mermaid flowchart, we can simultaneously update the data tables and ladder logic. Once the flowchart modifications are complete, click the `Generate` button to immediately create the ladder logic. Then click `Import` to bring it into your PLC program. For example, in the illustration above:

If you haven't changed the Mermaid graph flow, the default generated ladder logic looks like this:

![](media_auto\MermaidEditBefore.png)

After modifying the values in the Mermaid flowchart, the generated ladder logic looks like this:

![](media_auto\MermaidEditAfter.png)

##  Save and Open Project

Since each PLC program has quite a few step chains, storing them as files is very important.
All paths and sequence trees/MermaidCode/DataTables after the current configuration is completed can be saved.

![](media_auto\SaveProject.png)

### Save project

*   Use **File -> Save Project** to save the entire project state, including the tree structure ,Oes file path,ci_planner file path and the current BMK configurations.

    ![](media_auto\ProjectSave.png)

### Open project

*   Go to **File -> Open Project** from the menu bar.
*   The application will parse the project and display its structure in a tree view on the left.

# CIROS planner programming requirment

There are some rules when edit the Ciros-planner program to adjust this software tool.

## Cycle time chart edit

###  Export *.cts file for analysis
We need to export another *.cts file for analysis.

The following picture show the operation:

![](media_ciros\ExportCtsFile.png)

###  Cylinder edit
Cylinder edit should like this:

Merge with signals and actuators ,and the count must be correct.

![](media_ciros\Cylinder.png)

###  Servo edit 
If the servo have many commands,it should edit like this:

1:First row is actuator and fill with BMK,other row add with operation (have the really 
command), then merge these elements.

2:Merge all the operation and actuator.

3:As the operation elements have no BMK parameter ,so you should add the the BMK information 
in the "Function description" column.

![](media_ciros\Servo.png)

### IO signal edit
IO signal edit should like this:

![](media_ciros\IOSignal.png)
P4.1.3

### Actuators with one command edit
Actuators with one command should edit like this:

![](media_ciros\Actuators.png)

### Actuators with more than one command edit
The same as the servo edit.

### Grouping edit
The machine may have many group unit. The group should devide like this(use the seperation line):

![](media_ciros\SeperationLine.png)

This type of group deviding is not allowd,Because it will be complex to analyse the chart.

![](media_ciros\Group.png)
