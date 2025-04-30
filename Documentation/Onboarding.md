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

Add the ET.Api and ET.Web sites to the DefaultAppPool:
1. Navigate to Sites
2. Click on the site you want to add to the DefaultAppPool
3. Click on Basic Settings
4. Click on Select
5. Select the DefaultAppPool
6. Click OK
7. Click on Test Settings and ensure that the settings are correct which should return two green ticks
8. Click Close
9. Click OK
10. Repeat the above steps for the other site

The last step is to add the Singular virtual directory to the ET.Web site:
1. Navigate to the ET.Web site
2. Right-click on the site and click on Add Virtual Directory
3. Name the Virtual Directory Singular
4. Click on the elipse next to the Physical Path
5. Navigate to the singular-web folder inside the your cloned etfsa repository
6. Click on Files
7. Click OK
8. Click on Test Settings and ensure that the settings are correct which should return two green ticks
9. Click OK

# F. NODE
Ensure that node [14.21.3](https://nodejs.org/en/blog/release/v14.21.3/) is installed.

If you do not have NVM (Node Version Manager) installed, you can install it by running the following command in PowerShell:
```powershell
curl -o- https://raw.githubusercontent.com/nvm-sh/nvm/v0.40.1/install.sh | bash
```
If you have any issues, use the following link as a reference: [NVM](https://github.com/nvm-sh/nvm#git-install).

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