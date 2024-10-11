# A. REPOSITORIES
Clone the following repositories:  
* EtfSA Neo: [etfsa-neo](https://github.com/SingularSystems/etfsa-neo)

# B. SQL Server
Ensure that [SQL Server Developer edition](https://www.microsoft.com/en-za/sql-server/sql-server-downloads) is installed. (If you are running more than one SQL instance, [additional configuration may be required](https://github.com/SingularSystems/singular-wiki/blob/42e3df10a5dd56f422d54afb599b0bd16f3da0bf/Neo/Guides/SqlServerConfig.md))  

# C. Submodule Update
After cloning the repo, you need to update the submodules for the following projects:
* Singular.Server.48-CR40*
* Singular.Service.48-CR40*
* Singular.Web.48-CR40*

# D. Crystal Reports
Ensure that [Crystal Reports](\\SINGFSJHB\Software\Software\CrystalReports\VS 2022) is installed.

# E. IIS
After running the solution for the first time with both ET.Api and ET.Web as the startup project, the following steps need to be followed to configure IIS:

The following steps need to be followed to configure IIS:
1. Open IIS Manager
1. Create a new Application Pool
   1. Right-click on Application Pools
   1. Click on Add Application Pool
   1. Name the Application Pool to ETFSA
   1. Set the .NET CLR version to .NET CLR Version v4.0
   1. Click OK
   1. Right-click on the newly created Application Pool
   1. Click on Advanced Settings
   1. On the Identity Setting, click on the elipse
   1. Click on Custom Account
   1. Click on Set
   1. Enter the username and password of your local machine i.e SINGULAR\username
   1. Click OK
   1. Right-click on the newly created Application Pool
   1. Click on Recycle

You will now need to add the ET.Api and ET.Web sites to the newly created Application Pool:
1. Navigate to Sites
1. Click on the site you want to add to the ETFSA Application Pool
1. Click on Basic Settings
1. Click on Select
1. Select the ETFSA Application Pool
1. Click OK
1. Click on Test Settings and ensure that the settings are correct which should return two green ticks
1. Click Close
1. Click OK
1. Repeat the above steps for the other site

The last step is to add the Singular virtual folder to the two sites:
1. Navigate to the ET.Web site
1. Right-click on the site and click on Add Virtual Directory
1. Name the Virtual Directory Singular
1. Click on the elipse next to the Physical Path
1. Navigate to the singular-web folder
1. Click on Files
1. Click OK
1. Click on Connect as
1. Click on Specific User
1. Enter the username and password of your local machine i.e SINGULAR\username
1. Click OK
1. Click OK
1. Click on Test Settings and ensure that the settings are correct which should return two green ticks
1. Click OK

# F. NODE
Ensure that node [14.21.3](https://nodejs.org/en/blog/release/v14.21.3/) is installed.

If you do not have NVM (Node Version Manager) installed, you can install it by running the following command in PowerShell:
```powershell
curl -o- https://raw.githubusercontent.com/nvm-sh/nvm/v0.40.1/install.sh | bash
```
If you have any issues, use the following link as a reference: [NVM](https://github.com/nvm-sh/nvm#git-install)

Open a terminal as Administrator and run the following command to install Node 14.21.3:
```powershell
nvm install 14.21.3
```
Run the following command to set the default Node version to 14.21.3:
```powershell
nvm use 14.21.3
```

# G. REACT FRONTEND
Open the etfsa-neo-app.code-workspace file from the EtfSA.Neo.App folder.
Navigate to the terminal and run the following command:
```powershell
npm install
```
After the installation is complete, run the following command:
```powershell
npm start
```
The application should now be running on [http://localhost:3000](http://localhost:3000)