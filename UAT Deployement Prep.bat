cd C:\Clients\etfsa-neo\
if not exist "Deploy\ET.Web\Singular" mkdir Deploy\ET.Web\Singular
if not exist "Deploy\ET.Api" mkdir Deploy\ET.Api
if not exist "Deploy\ET.Neo.App" mkdir Deploy\ET.Neo.App
if not exist "Deploy\ET.Service" mkdir Deploy\ET.Service

xcopy /s /y Singular.Web\Files Deploy\ET.Web\Singular
if exist "Deploy\ET.Web\Web.config" del /q Deploy\ET.Web\Web.config

if exist "Deploy\ET.Api\Web.config" del /q Deploy\ET.Api\Web.config

xcopy /s /y EtfSA.Neo.App\build Deploy\ET.Neo.App
if exist "Deploy\ET.Neo.App\config.json" del /q Deploy\ET.Neo.App\config.json

cd EtfSA.Neo\ET.Service\bin\Debug
xcopy /s /y ET.Neo.Service.exe ..\..\..\..\Deploy\ET.Service
xcopy /s /y ET.Lib.dll ..\..\..\..\Deploy\ET.Service
xcopy /s /y Singular.Service.dll ..\..\..\..\Deploy\ET.Service
xcopy /s /y Singular.Web.dll ..\..\..\..\Deploy\ET.Service
xcopy /s /y Singular.Silverlight.dll ..\..\..\..\Deploy\ET.Service

pause