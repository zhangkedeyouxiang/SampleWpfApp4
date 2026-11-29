@echo off
for %%f in (%cd%) do set version=%%~nxf
pandoc --standalone --embed-resources --syntax-definition="iec61131-3.xml" --css=atmo_documentation.css --number-sections --table-of-contents -o Information_translate.html Information_translate.md