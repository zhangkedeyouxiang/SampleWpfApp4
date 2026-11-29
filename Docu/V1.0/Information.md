% Auto sequence gernerator based on CIROS planner 
% 2025-10-15

# Software brief

Running requir software : windowsdesktop-runtime-8.0;

Scope of use :Nexeed automation with Twincat programming.

The AutoSequenceGernerator is a software to automatically generate a sequence 
based on the CTS documents.When we are preparing a new station's software which 
use Nexeed Platform and Twincat software, most of the PLC program will generate 
by OES/CPS software, we need to edit the sequence program and it usually takes 
most of the programming time ,we need to check the CTS file and ask mechanical 
engineer how the machine works.

It can helps improve programming efficiency.

## Software interface
The software interface have 3 windows ,the first window is main window , the second 
is mermaid window ,the other is Peripheral BMK config windows. You can push the left-up 
position's button to change the windows.

### Main view
The main view have the menu bar area , the tool bar area, the data table area and 
log message area.

This is the main view of the software.

![](media\MainView.png)
P1.1.1

### Mermaid graph view
The mermaid view have the tool bar area , the mermaid graph code area, the mermaid 
graph chart area and log message area. 

When you generate a SFC.xml file, you can 
check the chart here,help you check the sequence program ,otherwise you need to check 
it in the Twincat program.

![](media\MermaidView.png)
P1.1.2


### Peripheral BMK view
The peripheral BMK view have the tool bar area , the config data table area, and 
log message area. 

As the peripheral BMK define may not unique,like this BMK:"Wp102M711" ,it can be 
a servo and it can also be a press system.In order to solve this case, when the BMK 
is blurry or conflicting, you should add line to edit the peripheral and BMK here ,
and after editing  it will auto connect.When generating the SFC.xml file ,it will 
first match this table.But if the peripheral is cylinder or Servo ,you don't need 
to add the connection.

![](media\PeripheralBMKView.png)
P1.1.3.1

Peripherals that can choose in the software.See the belowing table list:

![](media\PeripheralList.png)
P1.1.3.2

## Mermaid Graph brief

Picture:Left area is code, right area is chart.

![](media\MermaidGraph.png)
P1.2

Mermaid is a text-based diagramming tool that lets you describe flowcharts, 
sequence diagrams, state machines, Gantt charts, and more - all using plain text.
It's commonly used in documentation (like Markdown) or in development tools.
Mermaid is great for:
Explaining program logic or state machines (e.g., PLC or automation logic).

It can helps display the SFC logics.
             
## CIROS planner brief

Overview:
![](media\CirosPlanner.png)
P1.3

CIROS Planner is a software product for cycle-time planning and optimization of 
complex production systems (graphical, interactive planning of sequences, critical 
path, Gantt-style cycle diagrams).
When mechanical engineer edit the cycle-time program by using CIROS planner, then 
we can use the cycle time chart to generate SFC.xml sequence.

Mainly analysis the "Cycle time chart" part in CIROS planner software to generate 
the SFC.xml file.

## Software process

Software process :

![](media\Flow.png)
P1.4

The first step is preparing the files for generation.

The second step is set the sequence generation area according to the CIROS
planner view , fill the generation parameters in the software interface.

The third step is analyzing files : The software will extract useful information 
from all the above files and generate the Relation Summary Table . The table is 
used for generate the PLCopen sequence .
   
The fourth step is generation :  The software can generate the PLCopen sequence 
file and mermaid graph chart.

   A. The mermaid graph chart don't have relation with generated sequence files. it's 
   only for checking and comparing.

   B. We can also do some manual adjustment when generating the sequence by 
   changing the Relation Summary Table. The table can be edit like add line , 
   delete line and change line.

The fifth step is integration:
   After generating the PLCopen sequence ,you can copy/import the sequence 
   file to your own PLC program.

### Main process work flow:

![](media\ProcessExample.png)
P1.4.1


![](media\ProcessExample2.png)
P1.4.2


There have 3 methods to generate the SFC.xml file.

Method 1:Generating by relation summary data table,the table contain all the SFC 
logic and SFC elements. 

Operation: Config the CIROS planner file and other paramters, then "analysisCt" + 
"TableGenerate" ,this way the SFC.xml is generate by the data table.

Method 2:Generating by mermaid graph and dataTable, SFC logic mainly generate by the 
mermaid graph code and SFC elements come from the dataTable.

Method 3:Base of method 2, you can edit the mermaid graph code and do change when 
generating  
SFC.xml files.

To start the method 2/3, you need to operation the first method to display the data 
table and mermaid code.Base on this data , now you can edit the mermaid graph code 
 and push the "MermaidUpdateTable" + "MermaidGenerateXml" operation, then SFC.xml 
 will generated. If you don't edit the mermaid graph code ,push the "Update code"
 operation is also OK,then starting "MermaidGenerateXml" ,also can generate the 
 SFC.xml file.

# Software parameter
## Main view parameter

Picture:

![](media\OverView.png)
P2.1

  ------------------------------------------------------------------------
  **Parameter**      **Type**                      **Comments**
  ---------------- ------------------------------ ------------------------
  CiPlannerFilePath  Input/String                  CIROS planner file path

  OesXmlFilePath     Input/String                  Oes/Cps config.xml file
                                                   path

  TwincatFilePath    Input/String                  TwinCat file path ,Used
                                                   for import SFC.xml file

  TwinCatType        Input/Enum                    Vs2013/Vs2019/Shell
  
  StartTime          Input/Float                   Horizontal time value In
                                                   CIROS Planner's Cycle 
                                                   time chart view,Unit:s

  StopTime           Input/Ffoat                   Horizontal time value In
                                                   CIROS Planner's Cycle 
                                                   time chart view,Unit:s

  StartLine          Input/Int                     Index values in the
                                                   vertical  direction In 
                                                   CIROS Planner's Cycle 
                                                   time chart view

  StopLine           Input/Int                     Index values in the
                                                   vertical  direction In 
                                                   CIROS Planner's Cycle 
                                                   time chart view

  AddLine           Input/Int                      Index values in the
                                                   vertical  direction In 
                                                   CIROS Planner's Cycle 
                                                   time chart view,additonal 
                                                   line out of start-stop 
                                                   line,Multiple items 
                                                   separated by commas

  DeleteLine        Input/Int                      Index values in the
                                                   vertical  direction In 
                                                   CIROS Planner's Cycle 
                                                   time chart view,Block 
                                                   line between of start-
                                                   stop line,Multiple items
                                                    separated by commas

  SFCPousName       Input/String                   SFC.xml name when generating

  SFCXmlFilePath    Output/String                  SFC.xml generate folder
  ------------------------------------------------------------------------
  : Main view parameters

Mermaid filter parameter: this parmeter only influence the mermaid graph display 
,don't influence the SFC.xml generating.Look at the belowing picture, when there 
have a parrallel ,some node's end time may less than node,so there can be a
gap, this parameter will influence the mermaid graph display .If the gap is big
than the mermaid filter parameter , then this node may not correctly display in 
the mermaid graph.

![](media\MermaidFilter.png)
P2.1.1

## MermaidView parameter

Picture:
![](media\MermaidView.png)
P2.2

  ------------------------------------------------------------------------
  **Parameter**      **Input/ Output**             **Comments**
  ---------------- ------------------------------ ------------------------
  Node               Input/Node operate            Input new unique ID when       
                                                   execute add/remove node
                                                   Input known ID when execute
                                                    change node        

  PriviousNode       Input/Node operate            Start node when add/remove
                                                   Node

  NextNode           Input/Node operate            End node when add/remove
                                                   Node

  StartNode          Input/Alternative             Start node when add/remove
                                                   Alternative
  StopNode           Input/Alternative             End node when add/remove
                                                   Alternative

  ------------------------------------------------------------------------
  : Mermaid view parameters

## Peripheral BMK View parameter
 We use the BMK to distinguish the peripheral type. Most connection between BMK
 and peripheral type is stable.The software will generation the SFC action expression
 base the the BMK.The following picture show the default connection.
  
![](media\DefaultPeripheralList.png)

P2.3.1

 Because the BMK of some special peripherals is not fixed (for example, press 
 machines/cameras/robots), for peripherals with non-fixed BMKs, we need to 
 configure them manually and add a row on this view.

Picture:

![](media\PeripheralList.png)

![](media\PeripheralBMKView.png)
P2.3.2

At this view the data table's peripheral,vendor and Type column is selectable .
You only need to fill the BMK column' value , the value you need to follow 
the rulls.Othrewise it will have error in the log message box.

  ------------------------------------------------------------------------
  **Peripheral**      **Vendor**                     **Type**
  ---------------- ------------------------------ ------------------------
  Vision            Cognex                        Insight2000\
                                                  Insight8000

  Vision            Keyence                       Vs/Lj/Xg/Ivx

  Vision            Hikvision                     Hikvision

  Vision            Oms                           Oms

  Monitor           Burster                       9307\
                                                  9311

  ...               ...                           ...
  ------------------------------------------------------------------------
  : Peripheral BMK view parameters config example list

Difference between set the parameter or not. The belowing picture is a exmaple.

![](media\PeripheralBmkDifference.png)

P2.3.1

# How to use
## Preparation
1.We need to prepare the CTS related files and the OES/CPS related file before 
generation:

- CTS related files generated by CIROS planner software. 
- Config.xml file generate by OES/CPS software , after we finished preparing 
the OES/CPS project's model tree, we can get this file in the project subfolder.

2.What are these file used for:
- The *.modx file  supply sequence step's comments and BMK. 

- The *.ini file define sequence step's name ,action and relation ; it's 
 the most important file;

- The *.cts file match to the CTS view which help you select the generation area.

- The config.xml file supply sequence action's variable name.

  
## Analysis CIROS planner program


Before analyzing we need to manual set the generation area by edit the input parameters. 
The input parameters contain the start time ,stop time ,start line and stop line. You 
look at the CIROS Planner view and define which area need to generate .
Here is the select example ,you can see the below picuture which use three areas.

![](media\SelectArea.png)
P3.2

You can set the analysing parameter like this:

  ------------------------------------------------------------------------
  **Parameter**      **Input/ Output**             **Comments**
  ---------------- ------------------------------ ------------------------
  CiPlannerFilePath  Input                         C:\\Project\\AutomationInterface
                                                   \\Demo\\files\\03\\CTS_M6601286.230

  OesXmlFilePath     Input                         C:\\Project\\CRRC\\Program\\PLC
                                                   \\Stat240\\HMImodulo\\config.xml

  TwincatFilePath    Input                         C:\\temp\\MyTwinCATSolution3

  TwinCatType        Input                         Vs2013
  
  StartTime          Input                         36.9

  StopTime           Input                         92

  StartLine          Input                         32

  StopLine           Input                         42

  AddLine            Input                         

  DeleteLine         Input                         

  SfcPousName        Input                         SqM_Station_Home_

  ------------------------------------------------------------------------
  : Select area1: red box 1 in the picutre

  ------------------------------------------------------------------------
  **Parameter**      **Input/ Output**             **Comments**
  ---------------- ------------------------------ ------------------------
  TwinCatType        Input                         Vs2013
  
  StartTime          Input                         1.2

  StopTime           Input                         6.3

  StartLine          Input                         3

  StopLine           Input                         31

  AddLine            Input                         

  DeleteLine         Input                         5,6,7

  ------------------------------------------------------------------------
  : Select area2 ( red box 2 in the picutre),other comman parameter same as area1

  ------------------------------------------------------------------------
  **Parameter**      **Input/ Output**             **Comments**
  ---------------- ------------------------------ ------------------------
  TwinCatType        Input                         Vs2013
  
  StartTime          Input                         6.3

  StopTime           Input                         9.6

  StartLine          Input                         13

  StopLine           Input                         34

  AddLine            Input                         

  DeleteLine         Input                         

  ------------------------------------------------------------------------
  : Select area3  ( red box 3 in the picutre),other common parameter same as area1

After setting the parameter , we do the analyze by push the "AnalysisCt" button.

After analyze , the software will generate a Relation Summary Table.See the belowing
example picture(green box in the picture).

![](media\DataTable.png)
P3.2.1


1.Look at the table's row ,each row equal to a sequence step, it has the actions ,
the starting time and the comments. The "RelationName" column's value connect to its 
previous step.

2.If some row's "relations" column value bigger than 1 means this step has parallel branches.
You can see the number 9 and number 10 row in the table.

3.The "reltype" column means current step is a actuator or signaler. If the value is 3, 
the action is a signal ; if the value is 5,the action is actuator.

4.The "BMK" column means its unit name which matches OES/CPS model tree.

5.The "instance" column means the current action's instance ,because one action can 
execute more than one time.

6.We can also manually edit this table to do some adjustment. For example , we can 
add steps by add a line ,  delete a step by delete a line and also change a table line.

## Generate SFC.xml from data table

After analyzing the files ,then can do the sequence generation process by push the 
"TableGenerateXml" button.

1.We need to follow PLCopen standard to generate the xml file , like add SFC body , 
action body and binding the actions to step. It is very important .

2.There is no jump steps in the CTS files ,so we just need handling parallel diversion 
and confluence in the sequence.If we want to add the alternative diversion we need to 
add it in the mermaid graph code and generate SFC.xml file by merimaid code .

3.After analyzing the relation summary table , we can generate PLCopen sequence. 

4.Each table can only generate one sequence.

When finish generation SFC.xml file ,you can see the file path in the output windows or 
"SfcXmlFilePath" textBox.

## Integrate SFC to Twincat program

There are two ways to use the integrate generated sequence to your own plc program:

One way it's find the generation path and manual import the xml file to your software.

The other way is copy sequence from another TwinCAT program than manually paste the 
sequence file to your software. This way can open a temporary twinCat program to import 
the generated SFC.xml.Just push the "OpenTwincat" and "ImportToTwincat" button to 
fullfill this function in the software. It's more convenient when using this way.

After open/import the SFC.xml file,you can look at the outputbox message to check if it 
is successful(see the green box in the picture).

![](media\ImportToTwincat.png)
P3.4

## Edit BMK config parameter
Because the BMK of some special peripherals is not fixed (such as presses/cameras/robots), 
we need to manually configure peripherals with unfixed BMK, and need to add rows in this 
screen.This config parameters will influence the generation of the SFC.xml file.


Push the "Add line" button,will add a new line in the view,successively choose the 
peripheral ,Vendor and Type .Fill the BMK at the end , this BMK consist of only 4/5 letters
or numbers.Examle:A850. Need to compatible with the mechanical BMK list.

![](media\PeripheralBMKConfig.png)
P3.5
  
## Config.json file load default parameter
We can set the default view parameters by change in the config.json file in the file folder.
In the config.json file saved the default value parameters.
See the belowing picture.

![](media\ConfigJson.png)
P3.6

The software will read this file to load default parameter when start up.

## Open/Save relation summary data table and BMK config parameters

There is also the file save/open function in this software main view view.
Can only save data table and BMK configration data to the file. The file fomat is json.
When you finish opening a software file ,you also need to update the data table in the 
main view and the BMK parameter in the BMK view by push the update button. 
If you don't do this operation then the data won't display.

![](media\FileOperation.png)
P3.7

## Edit mermaid graph program: node/alternative
As we have generated the mermaid graph . If we have some changes and need to change the 
logic ,we can edit the mermaid graph code ,then change the mermaid graph chart and the SFC.xml
sequence.

After generat the data table ,then you can push the "Generate" button to see the mermaid 
graph chart in the mermaid view.Mermaid graph chart is used to display the mermaid graph 
view after analyzing the CTS files.If not analyzing the files in the main windows ,the 
mermaid graph will not be displayed.

As there is only parrallel branch in the CIROS planner and need to do some change in the
generate sequence. The software can edit the mermaid graph code ,such as add/delete/change 
node ,add/delete alternative brach. This change can also synchronous to data table influence
to generat SFC.xml file.It's more flexible.

Belowing is the operation step:

1.Fill the parameter in the mermaid view,Change the mermaid graph code by push the view's 
button.

2.Push the "update" and "generate" button,the mermaid graph view will immidiatly update.
You can check if your change is effective and reasonable.

3.Change the view to main view, push the "MermaidUpdateTable" button to get change form 
mermaid graph code, then push the "MermaidGenerateXml" button to generate the SFC.xml file.
now the change finished.

The different between "GenerateBMK" and "GenerateID" button is that the graph chart will 
display by BMK or UniqueId.

Display by BMK is more esay to understand.

![](media\GenerateBMK.png)

P3.8.1

Display by UniqieId ,we can use this graph to copy the node ,then paste to the parameter.

![](media\GenerateId.png)

P3.8.2

### Parameter editing requirment:
1.When use "AddNode" function, the parameter "Node" must fill the UniqueID and not used 
before; When use the others function, the parameter fill the UniqueID that you can fine 
in the view.


## generate SFC.xml from mermaid graph
This function only use when you changed the when manual edit the mermaid graph code.

After changed the mermaid graph code ,we want to generat the new SFC.xml file.How to do?

1.Change to the main view, push the "MermaidUpdateTable" , the data table will update .

2.Push the "MermaidGenerateXml" button, it will generate a SFC.xml file by mermaid code 
and data table, the mermaid code supply the logic and the data table supply the data.

## Integrate the SFC.xml file to your own program

After generate the xml file, the "SfcXmlFilePath" will display the file path.
We can use this file to integrate to your own plc program.

When we have intergrate to your new plc program ,you first need to change the SFC program
name , then do a OES/CPS export to change the declair box code.

  
# CIROS planner program requirment

## Cycle time chart edit

###  Export *.cts file for analysis
We need to export another *.cts file for analysis.

The following picture show the operation:

![](media\ExportCtsFile.png)
P4.1.0

###  Cylinder edit
Cylinder edit should like this:

Merge with signals and actuators ,and the count must be correct.

![](media\Cylinder.png)
P4.1.1

###  Servo edit 
If the servo have many commands,it should edit like this:

1:First row is actuator and fill with BMK,other row add with operation (have the really 
command), then merge these elements.

2:Merge all the operation and actuator.

3:As the operation elements have no BMK parameter ,so you should add the the BMK information 
in the "Function description" column.

![](media\Servo.png)
P4.1.2

### IO signal edit
IO signal edit should like this:

![](media\IOSignal.png)
P4.1.3

### Actuators with one command edit
Actuators with one command should edit like this:

![](media\Actuators.png)
P4.1.4

### Actuators with more than one command edit
The same as the servo edit.

### Grouping edit
The machine may have many group unit. The group should devide like this(use the seperation line):

![](media\SeperationLine.png)
P4.1.6


This type of group deviding is not allowd,Because it will be complex to analyse the chart.

![](media\Group.png)
P4.1.6.1